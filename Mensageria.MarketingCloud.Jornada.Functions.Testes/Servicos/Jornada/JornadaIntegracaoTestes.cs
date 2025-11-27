using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Interfaces;
using Mensageria.MarketingCloud.Jornada.Functions.Infra.Integracao.Jornada;
using Moq;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Documento.Jornada.Functions.Testes.Servicos.Jornada
{
    public class JornadaIntegracaoTestes
    {
        private const string UrlToken = "https://auth.example.com/token";
        private const string UrlJornada = "https://mc.example.com/journey";
        private const string ClientId = "client-id";
        private const string ClientSecret = "client-secret";

        private sealed class CapturedRequest
        {
            public HttpRequestMessage Request { get; init; } = default!;
            public string Body { get; init; } = string.Empty;
        }

        private sealed class TestHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> _dispatch;
            public List<CapturedRequest> Captured { get; } = new();

            public TestHandler(Func<HttpRequestMessage, HttpResponseMessage> dispatch) => _dispatch = dispatch;

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                string body = request.Content == null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                Captured.Add(new CapturedRequest { Request = request, Body = body });
                return _dispatch(request);
            }
        }

        private static (JornadaIntegracao sut, TestHandler handler) CriarSut(
            Func<HttpRequestMessage, HttpResponseMessage> dispatch,
            Action<Mock<IConfiguracaoAmbiente>>? cfg = null)
        {
            var handler = new TestHandler(dispatch);
            var httpClient = new HttpClient(handler);
            var factory = new Mock<IHttpClientFactory>();
            factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(httpClient);

            var ambiente = new Mock<IConfiguracaoAmbiente>();
            ambiente.SetupGet(a => a.UrlTokenMarketingCloud).Returns(UrlToken);
            ambiente.SetupGet(a => a.UrlJornadaMarketingCloud).Returns(UrlJornada);
            ambiente.SetupGet(a => a.IdClienteMarketingCloud).Returns(ClientId);
            ambiente.SetupGet(a => a.ChaveClienteMarketingCloud).Returns(ClientSecret);
            cfg?.Invoke(ambiente);

            var sut = new JornadaIntegracao(ambiente.Object, factory.Object);
            return (sut, handler);
        }

        [Fact]
        public async Task IniciarJornadaAsync_Deve_Concluir_Sucesso_Enviar_Bearer_E_Corpo_CamelCase()
        {
            var tokenBody = """{"access_token":"tok123","expires_in":3600}""";
            var (sut, handler) = CriarSut(req =>
            {
                var url = req.RequestUri!.ToString();
                if (url.StartsWith(UrlToken, StringComparison.OrdinalIgnoreCase))
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(tokenBody, Encoding.UTF8, "application/json") };

                if (url.StartsWith(UrlJornada, StringComparison.OrdinalIgnoreCase))
                    return new HttpResponseMessage(HttpStatusCode.Accepted) { Content = new StringContent("", Encoding.UTF8, "application/json") };

                return new HttpResponseMessage(HttpStatusCode.NotFound);
            });

            var dados = new Dictionary<string, object> { ["Foo"] = 123, ["BarBaz"] = "x" };
            await sut.IniciarJornadaAsync("APIEvent-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee", "contact-001", dados);

            var jornadaReq = handler.Captured.Last();

            var hasTypedAuth = jornadaReq.Request.Headers.Authorization is { Scheme: "Bearer", Parameter: "tok123" };
            var hasRawAuth = jornadaReq.Request.Headers.TryGetValues("Authorization", out var vals)
                             && vals.Any(v => v.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) && v.Contains("tok123"));
            Assert.True(hasTypedAuth || hasRawAuth);

            using var bodyDoc = JsonDocument.Parse(jornadaReq.Body);
            var root = bodyDoc.RootElement;

            Assert.Equal("contact-001", root.GetProperty("contactKey").GetString());
            Assert.Equal("APIEvent-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee", root.GetProperty("eventDefinitionKey").GetString());
            Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("status").GetString()));

            var dataEl = root.GetProperty("data");
            Assert.True(dataEl.TryGetProperty("Foo", out _));
            Assert.True(dataEl.TryGetProperty("BarBaz", out _));
        }

        [Fact]
        public async Task IniciarJornadaAsync_Deve_Serializar_Data_Respeitando_Defaults_Web_Para_Objetos_Mas_Preservando_Chaves_Do_Dicionario()
        {
            var tokenBody = """{"access_token":"tok123","expires_in":3600}""";
            var (sut, handler) = CriarSut(req =>
            {
                var url = req.RequestUri!.ToString();
                if (url.StartsWith(UrlToken, StringComparison.OrdinalIgnoreCase))
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(tokenBody, Encoding.UTF8, "application/json") };

                if (url.StartsWith(UrlJornada, StringComparison.OrdinalIgnoreCase))
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("", Encoding.UTF8, "application/json") };

                return new HttpResponseMessage(HttpStatusCode.NotFound);
            });

            var dados = new Dictionary<string, object>
            {
                ["MeuNumero"] = 42,
                ["NomeCompleto"] = "Ana",
                ["SubObjeto"] = new { ValorInterno = true, OutroCampo = "z" }
            };

            await sut.IniciarJornadaAsync("APIEvent-00000000-0000-0000-0000-000000000000", "ck", dados);

            var jornadaReq = handler.Captured.Last();
            using var body = JsonDocument.Parse(jornadaReq.Body);
            var root = body.RootElement;
            var data = root.GetProperty("data");

            Assert.True(data.TryGetProperty("MeuNumero", out _));
            Assert.True(data.TryGetProperty("NomeCompleto", out _));
            var sub = data.GetProperty("SubObjeto");
            Assert.True(sub.TryGetProperty("valorInterno", out _));
            Assert.True(sub.TryGetProperty("outroCampo", out _));
        }


        [Theory]
        [InlineData("""{"access_token":"","expires_in":3600}""")]
        [InlineData("""{"expires_in":3600}""")]
        [InlineData("""{"access_token":"tok","expires_in":0}""")]
        [InlineData("""{"access_token":"tok"}""")]
        public async Task IniciarJornadaAsync_Deve_Lancar_InvalidOperation_Se_Token_Ausente_ou_Expiracao_Invalida(string tokenResponse)
        {
            var (sut, _) = CriarSut(req =>
            {
                if (req.RequestUri!.ToString() == UrlToken)
                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(tokenResponse, Encoding.UTF8, "application/json")
                    };
                return new HttpResponseMessage(HttpStatusCode.OK);
            });

            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await sut.IniciarJornadaAsync("APIEvent-x", "C", new Dictionary<string, object>()));
        }

        [Fact]
        public async Task IniciarJornadaAsync_Deve_Lancar_HttpRequestException_Se_Jornada_Responder_NaoSucesso()
        {
            var tokenBody = """{"access_token":"tok123","expires_in":3600}""";
            var (sut, _) = CriarSut(req =>
            {
                if (req.RequestUri!.ToString() == UrlToken)
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(tokenBody, Encoding.UTF8, "application/json") };

                if (req.RequestUri!.ToString() == UrlJornada)
                    return new HttpResponseMessage(HttpStatusCode.InternalServerError)
                    {
                        Content = new StringContent(new string('x', 3000), Encoding.UTF8, "text/plain"),
                        ReasonPhrase = "Server Error"
                    };

                return new HttpResponseMessage(HttpStatusCode.NotFound);
            });

            await Assert.ThrowsAsync<HttpRequestException>(async () =>
                await sut.IniciarJornadaAsync("APIEvent-x", "C", new Dictionary<string, object>()));
        }

        [Fact]
        public async Task IniciarJornadaAsync_Deve_Enviar_ContentType_ApplicationJson()
        {
            var tokenBody = """{"access_token":"tok123","expires_in":3600}""";
            var (sut, handler) = CriarSut(req =>
            {
                if (req.RequestUri!.ToString() == UrlToken)
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(tokenBody, Encoding.UTF8, "application/json") };

                if (req.RequestUri!.ToString() == UrlJornada)
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("", Encoding.UTF8, "application/json") };

                return new HttpResponseMessage(HttpStatusCode.NotFound);
            });

            await sut.IniciarJornadaAsync("APIEvent-x", "C", new Dictionary<string, object> { ["A"] = 1 });

            var jornadaReq = handler.Captured.Last();
            Assert.Equal("application/json", jornadaReq.Request.Content!.Headers.ContentType!.MediaType);
            Assert.Equal("utf-8", jornadaReq.Request.Content!.Headers.ContentType!.CharSet!.ToLowerInvariant());
        }
               
    }
}
