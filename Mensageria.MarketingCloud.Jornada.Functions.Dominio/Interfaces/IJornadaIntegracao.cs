namespace Mensageria.MarketingCloud.Jornada.Functions.Dominio.Interfaces
{
    public interface IJornadaIntegracao
    {
        Task IniciarJornadaAsync(string chaveEventoApi, string chaveContato, Dictionary<string, dynamic> dados, CancellationToken ct = default);
    }
}
