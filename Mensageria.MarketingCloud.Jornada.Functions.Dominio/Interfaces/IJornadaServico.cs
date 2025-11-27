using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Modelo;

namespace Mensageria.MarketingCloud.Jornada.Functions.Dominio.Interfaces
{
    public interface IJornadaServico
    {
        Task EnviarComunicacaoAsync(Layout<ConfiguracaoJornada> layout);
    }
}
