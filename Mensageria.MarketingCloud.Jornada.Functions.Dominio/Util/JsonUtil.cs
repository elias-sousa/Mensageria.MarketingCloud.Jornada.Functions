using Newtonsoft.Json.Linq;

namespace Mensageria.MarketingCloud.Jornada.Functions.Dominio.Util
{
    public static class JsonUtil
    {
        public static string ObterValorPorJsonCaminho(this JObject json, string jsonCaminho)
        {
            if (json is null)
                throw new ArgumentNullException(nameof(json), "Parâmetro json não pode ser nulo.");
            if (string.IsNullOrWhiteSpace(jsonCaminho))
                throw new ArgumentNullException(nameof(jsonCaminho), "Parâmetro de busca não pode ser vazio.");

            var jToken = ObterPropriedade(json, jsonCaminho);

            return jToken.ToString();
        }

        public static string ObterPropriedade(JObject json, string jsonCaminho)
        {
            var token = json.SelectToken(jsonCaminho);

            return token == null
                ? throw new ArgumentException($"Propriedade não encontrada: {jsonCaminho}", nameof(jsonCaminho))
                : token.ToString();
        }
    }
}
