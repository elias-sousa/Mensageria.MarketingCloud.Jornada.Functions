using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Modelo;

namespace Mensageria.MarketingCloud.Jornada.Functions.Testes.Dominio.Modelo
{
    public class ConfiguracaoJornadaTests
    {
        [Fact]
        public void Deve_Inicializar_APIEvent_Vazio()
        {
            var c = new ConfiguracaoJornada();
            Assert.Equal(string.Empty, c.APIEvento);
        }

        [Fact]
        public void Deve_Definir_APIEvent()
        {
            var c = new ConfiguracaoJornada { APIEvento = "APIEvent-123" };
            Assert.Equal("APIEvent-123", c.APIEvento);
        }

        [Theory]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Deve_Preservar_Espacos_Em_APIEvent(string valor)
        {
            var c = new ConfiguracaoJornada { APIEvento = valor };
            Assert.Equal(valor, c.APIEvento);
        }

        [Fact]
        public void Deve_Aceitar_Texto_Long_APIEvent()
        {
            var longo = new string('A', 5000);
            var c = new ConfiguracaoJornada { APIEvento = longo };
            Assert.Equal(5000, c.APIEvento.Length);
        }
        [Fact]
        public void Validacao_Deve_Retornar_SemErros_Quando_APIEvento_Valido()
        {
            var cfg = new ConfiguracaoJornada { APIEvento = $"APIEvent-{Guid.NewGuid()}" };

            var erros = ConfiguracaoJornada.ValidarValores(cfg);

            Assert.Empty(erros);
        }

        [Theory]
        [InlineData("")]
        [InlineData("APIEvent-sem-guid")]
        [InlineData("qualquer")]
        public void Validacao_Deve_Retornar_Erro_Quando_APIEvento_Invalido(string apiEvento)
        {
            var cfg = new ConfiguracaoJornada { APIEvento = apiEvento };

            var erros = ConfiguracaoJornada.ValidarValores(cfg);

            Assert.Single(erros);
            Assert.StartsWith("APIEvento inválido:", erros[0]);
        }
    }
}
