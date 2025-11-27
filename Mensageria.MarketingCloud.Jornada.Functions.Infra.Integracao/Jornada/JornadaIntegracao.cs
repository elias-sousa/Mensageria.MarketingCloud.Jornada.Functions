using Mensageria.MarketingCloud.Jornada.Functions.Dominio.DTO;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.ObjetoValor;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Extensoes;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Interfaces;
using Mensageria.MarketingCloud.Jornada.Functions.Infra.Integracao.Abstracao;
using System.Text.Json;

namespace Mensageria.MarketingCloud.Jornada.Functions.Infra.Integracao.Jornada
{
    public class JornadaIntegracao : ApiBaseGenerica, IJornadaIntegracao
    {
        private readonly IConfiguracaoAmbiente _configuracao;
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public JornadaIntegracao(IConfiguracaoAmbiente configuracao, IHttpClientFactory httpFactory)
            : base(httpFactory) => _configuracao = configuracao;

        public async Task IniciarJornadaAsync(
            string chaveEventoApi,
            string chaveContato,
            Dictionary<string, object> dados, 
            CancellationToken ct = default)
        {
            var corpo = new JornadaEnvio(chaveContato, dados, chaveEventoApi, StatusJornada.Ativo.ObterDescricao());
            var token = await ObterTokenAsync(ct).ConfigureAwait(false);

            using var resposta = await PostJsonAsync(_configuracao.UrlJornadaMarketingCloud, corpo, token, ct)
                .ConfigureAwait(false);

            await AssegurarSucessoOuLancarAsync(resposta).ConfigureAwait(false);
        }

        private async Task<string> ObterTokenAsync(CancellationToken ct = default)
        {
            return await JornadaCache.ObterOuCriarTokenAsync(async () =>
            {
                var credencial = Credencial.CriarCredencialCliente(
                    _configuracao.IdClienteMarketingCloud!,
                    _configuracao.ChaveClienteMarketingCloud!);

                using var resposta = await PostJsonAsync(_configuracao.UrlTokenMarketingCloud, credencial, null, ct)
                    .ConfigureAwait(false);

                await AssegurarSucessoOuLancarAsync(resposta).ConfigureAwait(false);

                var (token, expiresIn) = await ExtrairTokenAsync(resposta).ConfigureAwait(false);
                if (string.IsNullOrWhiteSpace(token) || expiresIn <= 0)
                    throw new InvalidOperationException("Falha ao obter token do Marketing Cloud");

                return (token, expiresIn);
            }).ConfigureAwait(false);
        }

        private Task<HttpResponseMessage> PostJsonAsync(
            string url, object corpo, string? bearerToken = null, CancellationToken ct = default)
        {
            var json = JsonSerializer.Serialize(corpo, JsonOpts);
            return EnviarRequisicaoAsync(HttpMethod.Post, url, json, bearerToken, ct);
        }

        private static async Task<bool> AssegurarSucessoOuLancarAsync(HttpResponseMessage resposta)
        {
            if (resposta.IsSuccessStatusCode) return true;

            var corpo = await resposta.Content.ReadAsStringAsync().ConfigureAwait(false);
            var detalhe = corpo.Truncar(2048);
            throw new HttpRequestException(
                $"HTTP {(int)resposta.StatusCode} {resposta.ReasonPhrase}. Body: {detalhe}",
                null,
                resposta.StatusCode);
        }

        private static async Task<(string token, int expiresIn)> ExtrairTokenAsync(HttpResponseMessage resposta)
        {
            var corpo = await resposta.Content.ReadAsStringAsync().ConfigureAwait(false);

            try
            {
                using var doc = JsonDocument.Parse(corpo);
                var root = doc.RootElement;

                var token = root.TryGetProperty("access_token", out var at) ? at.GetString() : null;
                var expires = root.TryGetProperty("expires_in", out var exp) && exp.ValueKind == JsonValueKind.Number
                    ? exp.GetInt32()
                    : 0;

                return (token ?? string.Empty, expires);
            }
            catch (JsonException ex)
            {
                throw new FormatException($"Resposta de token não é um JSON válido. Conteúdo: {corpo.Truncar(512)}", ex);
            }
        }
    }
}
