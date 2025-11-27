using Azure.Messaging.ServiceBus;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Interfaces;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Modelo;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace Mensageria.MarketingCloud.Jornada.Functions.ServiceBus
{
    public class ProcessarComunicacaoJornada
    {
        private readonly ILogger<ProcessarComunicacaoJornada> _logger;
        private readonly IJornadaServico _jornadaServico;
        public ProcessarComunicacaoJornada(ILogger<ProcessarComunicacaoJornada> logger,
            IJornadaServico jornadaServico)
        {
            _logger = logger;
            _jornadaServico = jornadaServico;
        }

        [FunctionName("ProcessarComunicacaoJornada")]
        public async Task ProcessarComunicacaoJornadaAsync(
            [ServiceBusTrigger("comunicacao-jornada",
            Connection = "AzureWebJobsServiceBus")]
            ServiceBusReceivedMessage message)
        {
            try
            {
                var layout = Layout<ConfiguracaoJornada>.CriarLayout(message, _logger);

                _logger.BeginScope(new { DocumentoId = layout.Id });

                await _jornadaServico.EnviarComunicacaoAsync(layout);

            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Falha ao deserializar mensagem JSON");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar comunicação Jornada");
            }
        }
    }
}
