using System.Text.RegularExpressions;

namespace Mensageria.MarketingCloud.Jornada.Functions.Dominio.Modelo
{
    public partial class ConfiguracaoJornada 
    {
        [GeneratedRegex(@"^APIEvent-[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$", RegexOptions.CultureInvariant)]
        private static partial Regex ApiEventoRegex();
        public string APIEvento { get; set; } = string.Empty;

        public static List<string> ValidarValores(ConfiguracaoJornada configuracao)
        {
            var listaErros = new List<string>();

            if (!EhAPIEventoValido(configuracao.APIEvento))
                listaErros.Add("APIEvento inválido: use o padrão 'APIEvent-<GUID>' (ex.: APIEvent-4d56a8fb-ce7f-6b12-f752-6707c1448d20).");

            return listaErros;
        }

        private static bool EhAPIEventoValido(string? apiEvento)
        {
            return !string.IsNullOrWhiteSpace(apiEvento) && ApiEventoRegex().IsMatch(apiEvento.Trim());
        }
    }
}
