using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Interfaces;

namespace Mensageria.MarketingCloud.Jornada.Functions.Dominio.DTO
{
    public class ConfiguracaoAmbiente : IConfiguracaoAmbiente
    {
        public ConfiguracaoAmbiente()
        {
            IdClienteMarketingCloud = Environment.GetEnvironmentVariable("IdClienteMarketingCloud") ?? string.Empty;
            ChaveClienteMarketingCloud = Environment.GetEnvironmentVariable("ChaveClienteMarketingCloud") ?? string.Empty;
            UrlTokenMarketingCloud = Environment.GetEnvironmentVariable("UrlTokenMarketingCloud") ?? string.Empty;
            UrlJornadaMarketingCloud = Environment.GetEnvironmentVariable("UrlJornadaMarketingCloud") ?? string.Empty;
        }

        public string IdClienteMarketingCloud { get; set; }
        public string ChaveClienteMarketingCloud { get; set; }
        public string UrlTokenMarketingCloud { get; set; }
        public string UrlJornadaMarketingCloud { get; set; }
    }
}
