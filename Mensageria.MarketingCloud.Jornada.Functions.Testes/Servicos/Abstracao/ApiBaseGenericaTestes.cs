using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace Mensageria.MarketingCloud.Jornada.Functions.Testes.Servicos.Abstracao
{
    public sealed class CapturingHandler : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }
        public CancellationToken LastToken { get; private set; }
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _func;

        public CapturingHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> func)
        {
            _func = func;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            LastToken = cancellationToken;
            return _func(request, cancellationToken);
        }
    }

    public sealed class TestHttpClientFactory : IHttpClientFactory
    {
        private readonly HttpClient _client;
        public TestHttpClientFactory(HttpClient client) => _client = client;
        public HttpClient CreateClient(string name = null!) => _client;
        HttpClient IHttpClientFactory.CreateClient(string name) => _client;
    }

    public sealed class ApiBaseGenericaFake : Infra.Integracao.Abstracao.ApiBaseGenerica
    {
        public ApiBaseGenericaFake(IHttpClientFactory httpFactory) : base(httpFactory) { }
        public Task<HttpResponseMessage> ChamarAsync(HttpMethod metodo, string uri, string? corpoJson = null, string? token = null, CancellationToken ct = default)
            => EnviarRequisicaoAsync(metodo, uri, corpoJson, token, ct);
    }
    public class ApiBaseGenericaTestes
    {
        private static (ApiBaseGenericaFake SUT, CapturingHandler Handler) CriarSutRetornando(string content, HttpStatusCode code = HttpStatusCode.OK)
        {
            var handler = new CapturingHandler(async (_, __) =>
            {
                var resp = new HttpResponseMessage(code) { Content = new StringContent(content, Encoding.UTF8, "application/json") };
                return await Task.FromResult(resp);
            });
            var client = new HttpClient(handler);
            var factory = new TestHttpClientFactory(client);
            var sut = new ApiBaseGenericaFake(factory);
            return (sut, handler);
        }

        [Fact]
        public async Task Deve_Enviar_GET_Sem_Corpo_Sem_Token_Com_Accept_Json()
        {
            var (sut, handler) = CriarSutRetornando("{}");
            var resp = await sut.ChamarAsync(HttpMethod.Get, "http://exemplo.test/recurso");
            Assert.Equal(HttpMethod.Get, handler.LastRequest!.Method);
            Assert.Equal("http://exemplo.test/recurso", handler.LastRequest!.RequestUri!.ToString());
            Assert.Contains(new MediaTypeWithQualityHeaderValue("application/json"), handler.LastRequest!.Headers.Accept);
            Assert.Null(handler.LastRequest!.Content);
            Assert.Null(handler.LastRequest!.Headers.Authorization);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        }

        [Fact]
        public async Task Deve_Enviar_POST_Com_Corpo_Json_E_Bearer()
        {
            var (sut, handler) = CriarSutRetornando("{\"ok\":true}");
            var json = "{\"a\":1}";
            var token = "abc123";
            var resp = await sut.ChamarAsync(HttpMethod.Post, "http://exemplo.test/items", json, token);
            Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
            Assert.Equal("Bearer", handler.LastRequest!.Headers.Authorization!.Scheme);
            Assert.Equal(token, handler.LastRequest!.Headers.Authorization!.Parameter);
            Assert.NotNull(handler.LastRequest!.Content);
            Assert.Equal("application/json", handler.LastRequest!.Content!.Headers.ContentType!.MediaType);
            Assert.Equal(Encoding.UTF8.WebName, handler.LastRequest!.Content!.Headers.ContentType!.CharSet);
            
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Nao_Deve_Definir_Authorization_Quando_Token_Nulo_Vazio_Ou_Espaco(string? token)
        {
            var (sut, handler) = CriarSutRetornando("{}");
            await sut.ChamarAsync(HttpMethod.Get, "http://host/recurso", token: token);
            Assert.Null(handler.LastRequest!.Headers.Authorization);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Nao_Deve_Definir_Content_Quando_Corpo_Nulo_Vazio_Ou_Espaco(string? corpo)
        {
            var (sut, handler) = CriarSutRetornando("{}");
            await sut.ChamarAsync(HttpMethod.Put, "http://host/recurso", corpoJson: corpo);
            Assert.Null(handler.LastRequest!.Content);
        }

        [Fact]
        public async Task Deve_Passar_CancellationToken_E_Cancelar_Operacao()
        {
            var handler = new CapturingHandler(async (req, ct) =>
            {
                await Task.Delay(5000, ct);
                return new HttpResponseMessage(HttpStatusCode.OK);
            });
            var client = new HttpClient(handler);
            var factory = new TestHttpClientFactory(client);
            var sut = new ApiBaseGenericaFake(factory);
            using var cts = new CancellationTokenSource();
            cts.Cancel();
            await Assert.ThrowsAnyAsync<TaskCanceledException>(async () =>
                await sut.ChamarAsync(HttpMethod.Get, "http://exemplo/cancel", ct: cts.Token));
            Assert.True(handler.LastToken.IsCancellationRequested);
        }

        [Fact]
        public async Task Deve_Suportar_Varios_Metodos_HTTP()
        {
            var (sut, handler) = CriarSutRetornando("{}");
            await sut.ChamarAsync(HttpMethod.Delete, "http://host/del");
            Assert.Equal(HttpMethod.Delete, handler.LastRequest!.Method);
            await sut.ChamarAsync(HttpMethod.Head, "http://host/head");
            Assert.Equal(HttpMethod.Head, handler.LastRequest!.Method);
            await sut.ChamarAsync(HttpMethod.Patch, "http://host/patch", "{\"x\":1}");
            Assert.Equal(HttpMethod.Patch, handler.LastRequest!.Method);
        }

        [Fact]
        public async Task Deve_Manter_Apenas_Um_Accept_Json()
        {
            var (sut, handler) = CriarSutRetornando("{}");
            await sut.ChamarAsync(HttpMethod.Get, "http://host/um");
            await sut.ChamarAsync(HttpMethod.Get, "http://host/dois");
            Assert.Single(handler.LastRequest!.Headers.Accept);
        }

        [Fact]
        public async Task Deve_Propagar_HttpRequestException()
        {
            var handler = new CapturingHandler((_, __) => throw new HttpRequestException("falha"));
            var client = new HttpClient(handler);
            var factory = new TestHttpClientFactory(client);
            var sut = new ApiBaseGenericaFake(factory);
            await Assert.ThrowsAsync<HttpRequestException>(async () =>
                await sut.ChamarAsync(HttpMethod.Get, "http://host/erro"));
        }

        [Fact]
        public async Task Deve_Permitir_Ler_Conteudo_Apos_Chamada()
        {
            var (sut, _) = CriarSutRetornando("{\"demo\":true}");
            var resp = await sut.ChamarAsync(HttpMethod.Get, "http://host/leitura");
            var texto = await resp.Content.ReadAsStringAsync();
            Assert.Equal("{\"demo\":true}", texto);
        }
    }
}
