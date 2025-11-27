using System.Net.Http.Headers;
using System.Text;

namespace Mensageria.MarketingCloud.Jornada.Functions.Infra.Integracao.Abstracao
{
    public abstract class ApiBaseGenerica
    {

        private readonly IHttpClientFactory _httpFactory;

        protected ApiBaseGenerica(IHttpClientFactory httpFactory) => _httpFactory = httpFactory;

        protected async Task<HttpResponseMessage> EnviarRequisicaoAsync(
            HttpMethod metodo,
            string uri,
            string? corpoJson = null,
            string? tokenBearer = null,
            CancellationToken ct = default)
        {
          
            var client = _httpFactory.CreateClient();

            var request = CriarMensagem(metodo, uri, corpoJson, tokenBearer);

            var response = await client
                .SendAsync(request, HttpCompletionOption.ResponseContentRead, ct)
                .ConfigureAwait(false);

            return response;
        }

        private static HttpRequestMessage CriarMensagem(HttpMethod metodo, string uri, string? corpoJson, string? tokenBearer)
        {
            var requisicao = new HttpRequestMessage(metodo, uri);

            requisicao.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (!string.IsNullOrWhiteSpace(tokenBearer))
                requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenBearer);

            if (!string.IsNullOrWhiteSpace(corpoJson))
                requisicao.Content = new StringContent(corpoJson, Encoding.UTF8, "application/json");

            return requisicao;
        }
    }
}
