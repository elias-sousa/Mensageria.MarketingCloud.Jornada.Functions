using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Interfaces;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Modelo;
using Mensageria.MarketingCloud.Jornada.Functions.Servicos.Servico;
using Moq;

namespace Documento.Jornada.Functions.Testes.Servicos.Servico
{
    public class JornadaServicoTestes
    {
        private static Layout<ConfiguracaoJornada> CriarLayoutValido()
        {
            return new Layout<ConfiguracaoJornada>
            {
                Id = "D5239580373035284732392140626",
                Dados = "{\"BeneficioAvisoClienteDocumentoPendente\": { \"Destinatario\": { \"TipoSaida\": \"Jornada\", \"Papel\": \"comunicacao_beneficio_beneficiario\", \"TipoFuncao\": \"\", \"NomeDestino\": \"CACILDA IRACEMA IVETE SOLEDADE\", \"Destino\": \"raquel_tsantana@hotmail.com\" }, \"Segurado\": \"CACILDA IRACEMA IVETE SOLEDADE\", \"CPFSegurado\": \"10046149422\", \"Beneficiario\": \"CACILDA IRACEMA IVETE SOLEDADE\", \"CPFBeneficiario\": \"10046149422\", \"DocumentosParceiros\": { \"DocumentosParceiros\": { \"DocumentoParceiro\": \"33608308000173\" } }, \"Coberturas\": { \"Cobertura\": { \"Descricao\": \"DIT - DIÁRIA POR INCAPACIDADE TEMPORÁRIA COB. PRINCIPAL\", \"Inscricao\": \"1048333021583\" } }, \"NumeroProcesso\": \"1013142025\", \"FatoGerador\": \"INCAPACIDADE TEMPORÁRIA DOENÇA\", \"Celular\": \"5521999999999\", \"NumeroContrato\": \"\", \"Documentos\": { \"Documento\": [ { \"Nome\": \"Atestado médico\", \"DataSolicitacao\": \"21/08/2025 11:17:12\" }, { \"Nome\": \"Atestado médico\", \"DataSolicitacao\": \"21/08/2025 11:17:12\" } ] } }}",
                Configuracao = new ConfiguracaoJornada
                {
                    APIEvento = "APIEvent-84dc0883-e68e-d9ca-119b-fa069ee4c275"
                },
                Tags = new Dictionary<string, string>
                {
                    ["NomeSegurado"] = "BeneficioAvisoClienteDocumentoPendente.Segurado",
                    ["CPFSegurado"] = "$.BeneficioAvisoClienteDocumentoPendente.CPFSegurado",
                    ["NomeBeneficiario"] = "BeneficioAvisoClienteDocumentoPendente.Beneficiario",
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
                Destinatario = "hmongeral@mag.com.br"
            };
        }

        [Fact]
        public async Task EnviarComunicacaoAsync_FluxoFeliz_Deve_Chamar_Integracao_Com_Parametros_Certos()
        {
            var mockIntegracao = new Mock<IJornadaIntegracao>(MockBehavior.Strict);
            Dictionary<string, dynamic>? recebido = null;
            string? apiEvent = null;
            string? destinatario = null;

            mockIntegracao
                .Setup(i => i.IniciarJornadaAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<Dictionary<string, dynamic>>(),
                    It.IsAny<CancellationToken>()))
                .Callback<string, string, Dictionary<string, dynamic>, CancellationToken>((e, c, d, ct) =>
                {
                    apiEvent = e;
                    destinatario = c;
                    recebido = d;
                })
                .Returns(Task.CompletedTask);

            var sut = new JornadaServico(mockIntegracao.Object);
            var layout = CriarLayoutValido();

            await sut.EnviarComunicacaoAsync(layout);

            Assert.Equal(layout.Configuracao.APIEvento, apiEvent);
            Assert.Equal(layout.Destinatario, destinatario);
            Assert.NotNull(recebido);
            Assert.True(recebido!.ContainsKey("NomeSegurado"));
            Assert.Equal("CACILDA IRACEMA IVETE SOLEDADE", (string)recebido["NomeSegurado"]);
            Assert.True(recebido.ContainsKey("CPFSegurado"));
            Assert.Equal("10046149422", (string)recebido["CPFSegurado"]);
            Assert.True(recebido.ContainsKey("NomeBeneficiario"));
            Assert.True(recebido.ContainsKey("CPFBeneficiario"));
            Assert.True(recebido.ContainsKey("NumeroProcesso"));
            Assert.Equal("1013142025", (string)recebido["NumeroProcesso"]);
            Assert.True(recebido.ContainsKey("FatoGerador"));
            Assert.Equal("INCAPACIDADE TEMPORÁRIA DOENÇA", (string)recebido["FatoGerador"]);
            Assert.True(recebido.ContainsKey("CelularBeneficiario"));
            Assert.Equal("5521999999999", (string)recebido["CelularBeneficiario"]);
            Assert.True(recebido.ContainsKey("Coberturas"));
            Assert.True(recebido.ContainsKey("Documentos"));
            Assert.True(recebido.ContainsKey("DestinatarioTipo"));
            Assert.True(recebido.ContainsKey("DestinatarioPapel"));
            Assert.True(recebido.ContainsKey("DestinatarioNome"));

            mockIntegracao.Verify(i => i.IniciarJornadaAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<Dictionary<string, dynamic>>(),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task EnviarComunicacaoAsync_Deve_Lancar_Quando_ValorTagVierVazio()
        {
            var mockIntegracao = new Mock<IJornadaIntegracao>(MockBehavior.Strict);
            var sut = new JornadaServico(mockIntegracao.Object);

            var layout = CriarLayoutValido();
            layout.Tags["NomeSegurado"] = "";

            await Assert.ThrowsAnyAsync<ArgumentNullException>(() => sut.EnviarComunicacaoAsync(layout));

            mockIntegracao.Verify(i => i.IniciarJornadaAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<Dictionary<string, dynamic>>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task EnviarComunicacaoAsync_Deve_Lancar_ArgumentException_Quando_CaminhoErrado()
        {
            var mockIntegracao = new Mock<IJornadaIntegracao>(MockBehavior.Strict);
            var sut = new JornadaServico(mockIntegracao.Object);

            var layout = CriarLayoutValido();
            layout.Tags["NomeSegurado"] = "teste.caminhoerrado";
            await Assert.ThrowsAnyAsync<ArgumentException>(() => sut.EnviarComunicacaoAsync(layout));

            mockIntegracao.Verify(i => i.IniciarJornadaAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<Dictionary<string, dynamic>>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }


        [Theory]
        [InlineData("NomeSegurado")]
        [InlineData("CPFSegurado")]
        [InlineData("NumeroProcesso")]
        public async Task EnviarComunicacaoAsync_Deve_Lancar_Quando_Alguma_Chave_De_Tags_Tiver_Valor_Vazio(string chave)
        {
            var mockIntegracao = new Mock<IJornadaIntegracao>(MockBehavior.Strict);
            var sut = new JornadaServico(mockIntegracao.Object);

            var layout = CriarLayoutValido();
            layout.Tags[chave] = "";

            await Assert.ThrowsAnyAsync<Exception>(() => sut.EnviarComunicacaoAsync(layout));

            mockIntegracao.Verify(i => i.IniciarJornadaAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<Dictionary<string, dynamic>>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task EnviarComunicacaoAsync_Deve_Lancar_Quando_Tag_Apontar_Caminho_Inexistente()
        {
            var mockIntegracao = new Mock<IJornadaIntegracao>(MockBehavior.Strict);
            var sut = new JornadaServico(mockIntegracao.Object);

            var layout = CriarLayoutValido();
            layout.Tags["NomeSegurado"] = "BeneficioAvisoClienteDocumentoPendente.CampoInexistente";

            await Assert.ThrowsAnyAsync<Exception>(() => sut.EnviarComunicacaoAsync(layout));

            mockIntegracao.Verify(i => i.IniciarJornadaAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<Dictionary<string, dynamic>>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task EnviarComunicacaoAsync_Deve_Propagar_Excecao_Da_Integracao()
        {
            var mockIntegracao = new Mock<IJornadaIntegracao>(MockBehavior.Strict);
            mockIntegracao
                .Setup(i => i.IniciarJornadaAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<Dictionary<string, dynamic>>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("falha-integracao"));

            var sut = new JornadaServico(mockIntegracao.Object);
            var layout = CriarLayoutValido();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => sut.EnviarComunicacaoAsync(layout));
            Assert.Equal("falha-integracao", ex.Message);
        }

        [Fact]
        public async Task EnviarComunicacaoAsync_Deve_Extrair_Estruturas_Complexas_Coberturas_Documentos()
        {
            var mockIntegracao = new Mock<IJornadaIntegracao>(MockBehavior.Strict);
            Dictionary<string, dynamic>? recebido = null;

            mockIntegracao
                .Setup(i => i.IniciarJornadaAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<Dictionary<string, dynamic>>(),
                    It.IsAny<CancellationToken>()))
                .Callback<string, string, Dictionary<string, dynamic>, CancellationToken>((e, c, d, ct) => recebido = d)
                .Returns(Task.CompletedTask);

            var sut = new JornadaServico(mockIntegracao.Object);
            var layout = CriarLayoutValido();

            await sut.EnviarComunicacaoAsync(layout);

            Assert.NotNull(recebido);
            Assert.True(recebido!.ContainsKey("Coberturas"));
            Assert.True(recebido.ContainsKey("Documentos"));
            Assert.False(string.IsNullOrWhiteSpace(recebido["Coberturas"]?.ToString()));
            Assert.False(string.IsNullOrWhiteSpace(recebido["Documentos"]?.ToString()));
        }

        [Fact]
        public async Task EnviarComunicacaoAsync_Nao_Deve_Alterar_Objeto_Layout_Original()
        {
            var mockIntegracao = new Mock<IJornadaIntegracao>(MockBehavior.Strict);
            mockIntegracao
                .Setup(i => i.IniciarJornadaAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<Dictionary<string, dynamic>>(),
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var sut = new JornadaServico(mockIntegracao.Object);
            var layout = CriarLayoutValido();
            var snapshotTags = string.Join("|", layout.Tags.OrderBy(kv => kv.Key).Select(kv => kv.Key + "=" + kv.Value));
            var snapshotDados = layout.Dados;

            await sut.EnviarComunicacaoAsync(layout);

            var snapshotTagsApos = string.Join("|", layout.Tags.OrderBy(kv => kv.Key).Select(kv => kv.Key + "=" + kv.Value));
            Assert.Equal(snapshotTags, snapshotTagsApos);
            Assert.Equal(snapshotDados, layout.Dados);
        }
    }
}
