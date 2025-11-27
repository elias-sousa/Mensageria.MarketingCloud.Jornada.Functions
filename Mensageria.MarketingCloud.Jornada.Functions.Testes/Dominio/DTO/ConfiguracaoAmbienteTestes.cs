using Mensageria.MarketingCloud.Jornada.Functions.Dominio.DTO;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Interfaces;

namespace Mensageria.MarketingCloud.Jornada.Functions.Testes.Dominio.DTO
{
    public sealed class VariaveisAmbienteEscopo : IDisposable
    {
        private readonly Dictionary<string, string?> _anteriores;
        public VariaveisAmbienteEscopo(IDictionary<string, string?> novas)
        {
            _anteriores = novas.Keys.ToDictionary(k => k, k => Environment.GetEnvironmentVariable(k));
            foreach (var kv in novas) Environment.SetEnvironmentVariable(kv.Key, kv.Value);
        }
        public void Dispose()
        {
            foreach (var kv in _anteriores) Environment.SetEnvironmentVariable(kv.Key, kv.Value);
        }
    }

    public sealed class ConfiguracaoAmbienteTestes
    {
        private static readonly string[] Chaves =
        [
            "IdClienteMarketingCloud",
            "ChaveClienteMarketingCloud",
            "UrlTokenMarketingCloud",
            "UrlJornadaMarketingCloud",
        ];

        private static Dictionary<string, string?> Nulas() => Chaves.ToDictionary(k => k, k => (string?)null);

        [Fact]
        public void Deve_Implementar_Interface_IConfiguracaoAmbiente()
        {
            using var _ = new VariaveisAmbienteEscopo(Nulas());
            var cfg = new ConfiguracaoAmbiente();
            Assert.IsAssignableFrom<IConfiguracaoAmbiente>(cfg);
        }

        [Fact]
        public void Deve_Usar_Padroes_Quando_Variaveis_Inexistentes()
        {
            using var _ = new VariaveisAmbienteEscopo(Nulas());
            var cfg = new ConfiguracaoAmbiente();
            Assert.Equal(string.Empty, cfg.IdClienteMarketingCloud);
            Assert.Equal(string.Empty, cfg.ChaveClienteMarketingCloud);
            Assert.Equal(string.Empty, cfg.UrlTokenMarketingCloud);
            Assert.Equal(string.Empty, cfg.UrlJornadaMarketingCloud);
        }

        [Fact]
        public void Deve_Carregar_Valores_Das_Variaveis()
        {
            var vars = Nulas();
            vars["IdClienteMarketingCloud"] = "ID123";
            vars["ChaveClienteMarketingCloud"] = "CK_ABC";
            vars["UrlTokenMarketingCloud"] = "https://token.example";
            vars["UrlJornadaMarketingCloud"] = "https://journey.example";
            vars["RedicionarDestinatario"] = "false";
            vars["EnderecoRedirecionamento"] = "hmongeral-teste@mag.com.br";
            vars["TelefoneRedirecionamento"] = "+55-21-99999-0000";

            using var _ = new VariaveisAmbienteEscopo(vars);
            var cfg = new ConfiguracaoAmbiente();

            Assert.Equal("ID123", cfg.IdClienteMarketingCloud);
            Assert.Equal("CK_ABC", cfg.ChaveClienteMarketingCloud);
            Assert.Equal("https://token.example", cfg.UrlTokenMarketingCloud);
            Assert.Equal("https://journey.example", cfg.UrlJornadaMarketingCloud);
        }


        [Theory]
        [InlineData(" ")]
        [InlineData("abc")]
        [InlineData("1")]
        public void Deve_Lancar_FormatException_Quando_Redirecionamento_Invalido(string valor)
        {
            var vars = Nulas();
            vars["RedicionarDestinatario"] = valor;
            using var _ = new VariaveisAmbienteEscopo(vars);
            Assert.Throws<FormatException>(() => new ConfiguracaoAmbiente());
        }

        [Fact]
        public void Deve_Permitir_Sobrescrever_Propriedades_Apos_Criar()
        {
            var vars = Nulas();
            using var _ = new VariaveisAmbienteEscopo(vars);
            var cfg = new ConfiguracaoAmbiente
            {
                IdClienteMarketingCloud = "NOVO_ID",
                ChaveClienteMarketingCloud = "NOVA_CHAVE",
                UrlTokenMarketingCloud = "https://novo.token",
                UrlJornadaMarketingCloud = "https://nova.jornada",
            };

            Assert.Equal("NOVO_ID", cfg.IdClienteMarketingCloud);
            Assert.Equal("NOVA_CHAVE", cfg.ChaveClienteMarketingCloud);
            Assert.Equal("https://novo.token", cfg.UrlTokenMarketingCloud);
            Assert.Equal("https://nova.jornada", cfg.UrlJornadaMarketingCloud);
        }

        [Fact]
        public void Deve_Preservar_Espacos_Em_Branco_Nas_Strings()
        {
            var vars = Nulas();
            vars["IdClienteMarketingCloud"] = "  ";
            vars["ChaveClienteMarketingCloud"] = "   ";
            vars["UrlTokenMarketingCloud"] = " ";
            vars["UrlJornadaMarketingCloud"] = "    ";

            using var _ = new VariaveisAmbienteEscopo(vars);
            var cfg = new ConfiguracaoAmbiente();

            Assert.Equal("  ", cfg.IdClienteMarketingCloud);
            Assert.Equal("   ", cfg.ChaveClienteMarketingCloud);
            Assert.Equal(" ", cfg.UrlTokenMarketingCloud);
            Assert.Equal("    ", cfg.UrlJornadaMarketingCloud);
        }

        [Fact]
        public void Deve_Carregar_Parcialmente_Quando_Apenas_Algumas_Variaveis_Definidas()
        {
            var vars = Nulas();
            vars["IdClienteMarketingCloud"] = "ID_OK";
            vars["RedicionarDestinatario"] = "false";
            using var _ = new VariaveisAmbienteEscopo(vars);
            var cfg = new ConfiguracaoAmbiente();

            Assert.Equal("ID_OK", cfg.IdClienteMarketingCloud);
            Assert.Equal(string.Empty, cfg.ChaveClienteMarketingCloud);
            Assert.Equal(string.Empty, cfg.UrlTokenMarketingCloud);
            Assert.Equal(string.Empty, cfg.UrlJornadaMarketingCloud);
        }
    }
}