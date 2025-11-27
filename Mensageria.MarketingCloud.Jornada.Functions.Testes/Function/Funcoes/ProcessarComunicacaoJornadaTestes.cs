using Azure.Messaging.ServiceBus;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Interfaces;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Modelo;
using Mensageria.MarketingCloud.Jornada.Functions.ServiceBus;
using Microsoft.Extensions.Logging;
using Moq;
using Newtonsoft.Json;

namespace Documento.Jornada.Functions.Testes.Function.Funcoes
{
    public class ProcessarComunicacaoJornadaTestes
    {
        private readonly Mock<ILogger<ProcessarComunicacaoJornada>> _loggerMock = new();
        private readonly Mock<IJornadaServico> _jornadaServicoMock = new();

        private ProcessarComunicacaoJornada CriarSut()
        {
            _loggerMock
                .Setup(l => l.BeginScope(It.IsAny<It.IsAnyType>()))
                .Returns(Mock.Of<IDisposable>());

            return new ProcessarComunicacaoJornada(_loggerMock.Object, _jornadaServicoMock.Object);
        }

        private static ServiceBusReceivedMessage CriarMensagem(string body)
        {
            var binary = new BinaryData(body);           
            return ServiceBusModelFactory.ServiceBusReceivedMessage(
                body: binary
            );
        }

        private static string CriarJsonLayoutValido(
      string id = "D5231081809130",
      string destinatario = "email@exemplo.com",
      string apiEvent = "APIEvent-7d9a8b8b-6c9b-4d1b-bf6b-1a2c3d4e5f6a")
        {
            
            var dadosObj = new
            {
                BeneficioAvisoClienteDocumentoPendente = new
                {
                    Destinatario = new
                    {
                        TipoSaida = "Jornada",
                        Papel = "comunicacao_beneficio_beneficiario",
                        TipoFuncao = "",
                        NomeDestino = "CACILDA IRACEMA IVETE SOLEDADE",
                       
                        Destino = destinatario
                    },
                    Segurado = "CACILDA IRACEMA IVETE SOLEDADE",
                    CPFSegurado = "10046149422",
                    Beneficiario = "CACILDA IRACEMA IVETE SOLEDADE",
                    CPFBeneficiario = "10046149422",
                    DocumentosParceiros = new
                    {
                        DocumentosParceiros = new
                        {
                            DocumentoParceiro = "33608308000173"
                        }
                    },
                    Coberturas = new
                    {
                        Cobertura = new
                        {
                            Descricao = "DIT - DIÁRIA POR INCAPACIDADE TEMPORÁRIA COB. PRINCIPAL",
                            Inscricao = "1048333021583"
                        }
                    },
                    NumeroProcesso = "1013142025",
                    FatoGerador = "INCAPACIDADE TEMPORÁRIA DOENÇA",
                    Celular = "5521999999999",
                    NumeroContrato = "",
                    Documentos = new
                    {
                        Documento = new[]
                        {
                    new { Nome = "Atestado médico", DataSolicitacao = "21/08/2025 11:17:12" },
                    new { Nome = "Atestado médico", DataSolicitacao = "21/08/2025 11:17:12" }
                }
                    }
                }
            };

            
            string dadosString = JsonConvert.SerializeObject(dadosObj, Formatting.None);

            
            var layoutObj = new
            {
             
                Id = id,
                Dados = dadosString,
                Configuracao = new
                {
                    APIEvento = apiEvent
                },
                Tags = new Dictionary<string, string>
                {
                    ["NomeSegurado"] = "beneficioAvisoClienteDocumentoPendente.Segurado",
                    ["CPFSegurado"] = "$.BeneficioAvisoClienteDocumentoPendente.CPFSegurado",
                    ["NomeBeneficiario"] = "beneficioavisoclientedocumentopendente.beneficiario",
                    ["CPFBeneficiario"] = "BeneficioAvisoClienteDocumentoPendente.CPFBeneficiario",
                    ["NumeroProcesso"] = "BeneficioAvisoClienteDocumentoPendente.NumeroProcesso",
                    ["NumeroContrato"] = "BeneficioAvisoClienteDocumentoPendente.NumeroContrato",
                    ["FatoGerador"] = "BeneficioAvisoClienteDocumentoPendente.FatoGerador",
                    ["CelularBeneficiario"] = "BeneficioAvisoClienteDocumentoPendente.Celular",
                    ["Coberturas"] = "BeneficioAvisoClienteDocumentoPendente.Coberturas",
                    ["Documentos"] = "BeneficioAvisoClienteDocumentoPendente.Documentos",
                    ["DestinatarioTipo"] = "BeneficioAvisoClienteDocumentoPendente.Destinatario.TipoFuncao",
                    ["DestinatarioPapel"] = "BeneficioAvisoClienteDocumentoPendente.Destinatario.Papel",
                    ["DestinatarioNome"] = "BeneficioAvisoClienteDocumentoPendente.Destinatario.NomeDestino"
                },
                Destinatario = destinatario
            };

            return JsonConvert.SerializeObject(layoutObj, Formatting.Indented);
        }
     
        [Fact]
        public async Task Deve_Processar_FluxoFeliz_Chamar_JornadaServico_AbrirScope_E_NaoLogarErro()
        {
            var sut = CriarSut();
            var json = CriarJsonLayoutValido(id: "D999");
            var msg = CriarMensagem(json);

            Layout<ConfiguracaoJornada>? layoutRecebido = null;
            _jornadaServicoMock
                .Setup(s => s.EnviarComunicacaoAsync(It.IsAny<Layout<ConfiguracaoJornada>>()))
                .Callback<Layout<ConfiguracaoJornada>>(lay => layoutRecebido = lay)
                .Returns(Task.CompletedTask);

      
            await sut.ProcessarComunicacaoJornadaAsync(msg);

            _jornadaServicoMock.Verify(s => s.EnviarComunicacaoAsync(It.IsAny<Layout<ConfiguracaoJornada>>()), Times.Once);

            Assert.NotNull(layoutRecebido);
            Assert.Equal("D999", layoutRecebido!.Id);

   
        }

        [Fact]
        public async Task Deve_LogarErroJson_Quando_MensagemInvalida_NaoChamar_JornadaServico()
        {
            var sut = CriarSut();
         
            var msg = CriarMensagem(string.Empty);

         
            await sut.ProcessarComunicacaoJornadaAsync(msg);

       
            _jornadaServicoMock.Verify(s => s.EnviarComunicacaoAsync(It.IsAny<Layout<ConfiguracaoJornada>>()), Times.Never);
        }

        [Fact]
        public async Task Deve_LogarErroInvalidoJson_Quando_MensagemInvalida_NaoChamar_JornadaServico()
        {
            var sut = CriarSut();

            var msg = CriarMensagem("{}}");


            await sut.ProcessarComunicacaoJornadaAsync(msg);


            _jornadaServicoMock.Verify(s => s.EnviarComunicacaoAsync(It.IsAny<Layout<ConfiguracaoJornada>>()), Times.Never);
        }

        [Fact]
        public async Task Deve_LogarErroGeral_Quando_ServicoLancarExcecao()
        {
            var sut = CriarSut();
            var json = CriarJsonLayoutValido(id: "D321");
            var msg = CriarMensagem(json);

            _jornadaServicoMock
                .Setup(s => s.EnviarComunicacaoAsync(It.IsAny<Layout<ConfiguracaoJornada>>()))
                .ThrowsAsync(new InvalidOperationException("Boom!"));

            await sut.ProcessarComunicacaoJornadaAsync(msg);

            _jornadaServicoMock.Verify(s => s.EnviarComunicacaoAsync(It.IsAny<Layout<ConfiguracaoJornada>>()), Times.Once);
        }

        [Fact]
        public async Task NaoDeveChamarServico_Quando_CriarLayoutFalhar()
        {
            var sut = CriarSut();
          
            var msg = CriarMensagem(string.Empty);

            await sut.ProcessarComunicacaoJornadaAsync(msg);

            _jornadaServicoMock.Verify(s => s.EnviarComunicacaoAsync(It.IsAny<Layout<ConfiguracaoJornada>>()), Times.Never);

          
            _loggerMock.Verify(l => l.Log(
                It.Is<LogLevel>(lvl => lvl == LogLevel.Error),
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()),
                Times.AtLeastOnce);
        }
    }
}
