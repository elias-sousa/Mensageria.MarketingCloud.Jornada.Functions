using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Interfaces;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Modelo;

namespace Mensageria.MarketingCloud.Jornada.Functions.Servicos.Servico
{
    public class JornadaServico : IJornadaServico
    {
        private readonly IJornadaIntegracao _jornadaIntegracao;
        public JornadaServico(IJornadaIntegracao jornadaIntegracao)
        {
            _jornadaIntegracao = jornadaIntegracao;
        }

        public async Task EnviarComunicacaoAsync(Layout<ConfiguracaoJornada> layout)
        {
            Dictionary<string, dynamic> modeloDadosJornada = Layout<ConfiguracaoJornada>.ObterModeloDadosJornada(layout);

            await _jornadaIntegracao.IniciarJornadaAsync(
               layout.Configuracao.APIEvento, layout.Destinatario, modeloDadosJornada);
        }
    }
}
