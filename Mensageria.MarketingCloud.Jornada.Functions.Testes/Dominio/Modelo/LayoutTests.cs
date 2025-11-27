using Azure.Messaging.ServiceBus;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Modelo;
using Microsoft.Extensions.Logging;
using Moq;
using Newtonsoft.Json;
using System.Text;

namespace Mensageria.MarketingCloud.Jornada.Functions.Testes.Dominio.Modelo
{

    public class LayoutTests
    {
        Mock<ILogger> _logger = new Mock<ILogger>();

        private sealed class OutraConfig
        {
            public string Nome { get; set; } = string.Empty;
            public int Nivel { get; set; }
        }

        private static string GuidValido() => Guid.NewGuid().ToString();

        private static Layout<ConfiguracaoJornada> MontarLayoutValido()
        {
            return new Layout<ConfiguracaoJornada>
            {
                Id = "D1234560439804",
                Dados = "{\"ok\":true}",
                Tags = new Dictionary<string, string> { ["k"] = "v" },
                Destinatario = "alguem@exemplo.com",
                Configuracao = new ConfiguracaoJornada { APIEvento = $"APIEvent-{GuidValido()}" }
            };
        }

        private static ServiceBusReceivedMessage CriarMensagem(object obj)
        {
            var json = JsonConvert.SerializeObject(obj);
            var bytes = Encoding.Default.GetBytes(json);
            return ServiceBusModelFactory.ServiceBusReceivedMessage(
                body: new BinaryData(bytes)
            );
        }


        [Fact]
        public void Deve_Inicializar_Padroes()
        {
            var l = new Layout<ConfiguracaoJornada>();
            Assert.Equal(string.Empty, l.Id);
            Assert.Equal(string.Empty, l.Dados);
            Assert.NotNull(l.Configuracao);
            Assert.IsType<ConfiguracaoJornada>(l.Configuracao);
            Assert.NotNull(l.Tags);
            Assert.Empty(l.Tags);
            Assert.Equal(string.Empty, l.Destinatario);
        }

        [Fact]
        public void Deve_Definir_Propriedades_Basicas()
        {
            var l = new Layout<ConfiguracaoJornada>
            {
                Id = "D123",
                Dados = "{\"x\":1}",
                Destinatario = "alguem@exemplo.com"
            };
            l.Configuracao.APIEvento = "APIEvent-001";
            Assert.Equal("D123", l.Id);
            Assert.Equal("{\"x\":1}", l.Dados);
            Assert.Equal("alguem@exemplo.com", l.Destinatario);
            Assert.Equal("APIEvent-001", l.Configuracao.APIEvento);
        }

        [Fact]
        public void Deve_Adicionar_Atualizar_Remover_Tags()
        {
            var l = new Layout<ConfiguracaoJornada>();
            l.Tags["A"] = "1";
            l.Tags["B"] = "2";
            l.Tags["A"] = "3";
            Assert.Equal(2, l.Tags.Count);
            Assert.Equal("3", l.Tags["A"]);
            Assert.True(l.Tags.Remove("B"));
            Assert.False(l.Tags.ContainsKey("B"));
        }
        
        [Fact]
        public void Deve_Ter_Tags_Independentes_Entre_Instancias()
        {
            var l1 = new Layout<ConfiguracaoJornada>();
            var l2 = new Layout<ConfiguracaoJornada>();
            l1.Tags["K"] = "V";
            Assert.True(l1.Tags.ContainsKey("K"));
            Assert.False(l2.Tags.ContainsKey("K"));
            Assert.NotSame(l1.Tags, l2.Tags);
        }

        [Fact]
        public void Deve_Ter_Configuracao_Independente_Entre_Instancias()
        {
            var l1 = new Layout<ConfiguracaoJornada>();
            var l2 = new Layout<ConfiguracaoJornada>();
            Assert.NotSame(l1.Configuracao, l2.Configuracao);
        }

        [Fact]
        public void Deve_Permitir_Tipo_Generico_Diferente()
        {
            var l = new Layout<OutraConfig>();
            Assert.NotNull(l.Configuracao);
            l.Configuracao.Nome = "Teste";
            l.Configuracao.Nivel = 7;
            Assert.Equal("Teste", l.Configuracao.Nome);
            Assert.Equal(7, l.Configuracao.Nivel);
        }

        [Fact]
        public void Deve_Trocar_Instancia_Configuracao()
        {
            var l = new Layout<ConfiguracaoJornada>();
            var nova = new ConfiguracaoJornada { APIEvento = "APIEvent-X" };
            l.Configuracao = nova;
            Assert.Same(nova, l.Configuracao);
            Assert.Equal("APIEvent-X", l.Configuracao.APIEvento);
        }

        [Fact]
        public void Deve_Serializar_e_Desserializar_Com_SystemTextJson()
        {
            var l = new Layout<ConfiguracaoJornada>
            {
                Id = "D999",
                Dados = "{\"ok\":true}",
                Destinatario = "dest@ex.com",
                Configuracao = new ConfiguracaoJornada { APIEvento = "APIEvent-XYZ" },
                Tags = new Dictionary<string, string> { ["um"] = "1", ["dois"] = "2" }
            };
            var json = System.Text.Json.JsonSerializer.Serialize(l);
            var back = System.Text.Json.JsonSerializer.Deserialize<Layout<ConfiguracaoJornada>>(json);
            Assert.NotNull(back);
            Assert.Equal("D999", back!.Id);
            Assert.Equal("{\"ok\":true}", back.Dados);
            Assert.Equal("dest@ex.com", back.Destinatario);
            Assert.NotNull(back.Configuracao);
            Assert.Equal("APIEvent-XYZ", back.Configuracao.APIEvento);
            Assert.Equal(2, back.Tags.Count);
            Assert.Equal("1", back.Tags["um"]);
            Assert.Equal("2", back.Tags["dois"]);
        }

        [Theory]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Deve_Preservar_Espacos_Em_Strings(string valor)
        {
            var l = new Layout<ConfiguracaoJornada>
            {
                Id = valor,
                Dados = valor,
                Destinatario = valor
            };
            Assert.Equal(valor, l.Id);
            Assert.Equal(valor, l.Dados);
            Assert.Equal(valor, l.Destinatario);
        }

        [Fact]
        public void Deve_Aceitar_Strings_Grandes()
        {
            var grande = new string('Z', 10000);
            var l = new Layout<ConfiguracaoJornada> { Id = grande, Dados = grande, Destinatario = grande };
            Assert.Equal(10000, l.Id.Length);
            Assert.Equal(10000, l.Dados.Length);
            Assert.Equal(10000, l.Destinatario.Length);
        }

        [Fact]
        public void Deve_Permitir_Substituir_Dicionario_Tags()
        {
            var l = new Layout<ConfiguracaoJornada>();
            var novo = new Dictionary<string, string> { ["a"] = "1" };
            l.Tags = novo;
            Assert.Same(novo, l.Tags);
            Assert.Single(l.Tags);
            Assert.Equal("1", l.Tags["a"]);
        }

        [Fact]
        public void Deve_Permitir_Limpar_Tags()
        {
            var l = new Layout<ConfiguracaoJornada>();
            l.Tags["a"] = "1";
            l.Tags.Clear();
            Assert.Empty(l.Tags);
        }

        [Fact]
        public void Deve_Permitir_Destinatario_Email_Arbitrario()
        {
            var l = new Layout<ConfiguracaoJornada> { Destinatario = "x@y.z" };
            Assert.Equal("x@y.z", l.Destinatario);
        }

        [Fact]
        public void Validacao_Deve_Retornar_SemErros_Quando_Tudo_Valido()
        {
            var layout = MontarLayoutValido();

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Empty(erros);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("X123")]     
        [InlineData("D12X")]     
        public void Validacao_Deve_Retornar_Erro_Quando_Id_Invalido(string id)
        {
            var layout = MontarLayoutValido();
            layout.Id = id;

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains("Id inválido: deve seguir o padrão 'D' + numérico (ex.: D523727292798).", erros);
        }

        [Fact]
        public void Validacao_Deve_Retornar_Erro_Quando_Dados_Vazio()
        {
            var layout = MontarLayoutValido();
            layout.Dados = string.Empty;

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains("Dados inválido: não pode ser vazio.", erros);
        }

        [Theory]
        [InlineData("{invalid")]      
        [InlineData("not-json")]      
        public void Validacao_Deve_Retornar_Erro_Quando_Dados_JSONMalformado(string dados)
        {
            var layout = MontarLayoutValido();
            layout.Dados = dados;

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains("Dados inválido: JSON malformado.", erros);
        }

        [Theory]
        [InlineData("\"string-literal\"")]
        [InlineData("123")]
        [InlineData("true")]
        public void Validacao_Deve_Retornar_Erro_Quando_Dados_NaoObjetoNemArray(string dados)
        {
            var layout = MontarLayoutValido();
            layout.Dados = dados;

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains("Dados inválido: deve ser um objeto ou array JSON.", erros);
        }

        [Fact]
        public void Validacao_Deve_Aceitar_Quando_Dados_Objeto()
        {
            var layout = MontarLayoutValido();
            layout.Dados = "{\"a\":1}";

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.DoesNotContain("Dados inválido: deve ser um objeto ou array JSON.", erros);
            Assert.DoesNotContain("Dados inválido: JSON malformado.", erros);
        }

        [Fact]
        public void Validacao_Deve_Aceitar_Quando_Dados_Array()
        {
            var layout = MontarLayoutValido();
            layout.Dados = "[{\"a\":1}]";

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.DoesNotContain("Dados inválido: deve ser um objeto ou array JSON.", erros);
            Assert.DoesNotContain("Dados inválido: JSON malformado.", erros);
        }

        [Fact]
        public void Validacao_Deve_Retornar_Erro_Quando_Tags_Nulas()
        {
            var layout = MontarLayoutValido();
            layout.Tags = null!;

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains("Tags inválido: é necessário pelo menos um item.", erros);
        }

        [Fact]
        public void Validacao_Deve_Retornar_Erro_Quando_Tags_chaves()
        {
            var layout = MontarLayoutValido();
            layout.Tags = new Dictionary<string, string>{{ "", "B" }};

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains("Tags inválido: é necessário pelo menos um item.", erros);
        }

        [Fact]
        public void Validacao_Deve_Retornar_Erro_Quando_Tags_valor()
        {
            var layout = MontarLayoutValido();
            layout.Tags = new Dictionary<string, string> { { "B", "" } };

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains("Tags inválido: é necessário pelo menos um item.", erros);
        }

        [Fact]
        public void Validacao_Deve_Retornar_Erro_Quando_Tags_Vazias()
        {
            var layout = MontarLayoutValido();
            layout.Tags = [];

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains("Tags inválido: é necessário pelo menos um item.", erros);
        }

        [Theory]
        [InlineData("")]                       
        [InlineData("destinatario-invalido")]         
        public void Validacao_Deve_Retornar_Erro_Quando_Destinatario_Invalido(string dest)
        {
            var layout = MontarLayoutValido();
            layout.Destinatario = dest;

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains("Destinatário inválido: informe um e-mail válido ou celular no padrão '55DD9XXXXXXXX'.", erros);
        }

        [Theory]
        [InlineData("")]
        [InlineData("0021992612699")]
        [InlineData("992612699")]
        public void Validacao_Deve_Retornar_Erro_Quando_DestinatarioTelefone_Invalido(string dest)
        {
            var layout = MontarLayoutValido();
            layout.Destinatario = dest;

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains("Destinatário inválido: informe um e-mail válido ou celular no padrão '55DD9XXXXXXXX'.", erros);
        }



        [Theory]
        [InlineData("")]
        [InlineData("@gmail.com")]
        [InlineData("mail@")]
        [InlineData("nome..sobrenome@empresa.com")]
        [InlineData(".nome@empresa.com")]
        [InlineData("nome@-dominio.com")]
        [InlineData("nome@empresa..com")]
        [InlineData("nome@empresa.c")]
        [InlineData("no me@empresa.com")]
        public void Validacao_Deve_Retornar_Erro_Quando_Destinatario_Email_Invalido(string dest)
        {
            var layout = MontarLayoutValido();
            layout.Destinatario = dest;

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains("Destinatário inválido: informe um e-mail válido ou celular no padrão '55DD9XXXXXXXX'.", erros);
        }

        [Fact]
        public void Validacao_Deve_Aceitar_Destinatario_Telefone_Valido()
        {
            var layout = MontarLayoutValido();
            layout.Destinatario = "5592987654321"; 

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.DoesNotContain("Destinatário inválido: informe um e-mail válido ou celular no padrão '55DD9XXXXXXXX'.", erros);
        }

        [Fact]
        public void Validacao_Deve_Acrescentar_Erros_De_ConfiguracaoJornada_Quando_Invalida()
        {
            var layout = MontarLayoutValido();
            layout.Configuracao.APIEvento = "qualquer_coisa";

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains(erros, e => e.StartsWith("APIEvento inválido"));
        }

        [Fact]
        public void Validacao_Deve_Retornar_Erro_Quando_TipoEhConfiguracaoJornada_E_ConfigNula()
        {
            var layout = MontarLayoutValido();
            layout.Configuracao = null!;

            var erros = Layout<ConfiguracaoJornada>.ValidarValores(layout);

            Assert.Contains("Configuração inválida: não pode ser nulo.", erros);
        }

        [Fact]
        public void Validacao_Nao_Deve_Verificar_Config_Quando_TipoGenerico_Diferente()
        {
            var outro = new Layout<LayoutTests.OutraConfig>
            {
                Id = "D1",
                Dados = "{\"ok\":true}",
                Tags = new Dictionary<string, string> { ["k"] = "v" },
                Destinatario = "alguem@exemplo.com",
                Configuracao = new LayoutTests.OutraConfig() 
            };

            var erros = Layout<LayoutTests.OutraConfig>.ValidarValores(outro);

            Assert.DoesNotContain("Configuração inválida: não pode ser nulo.", erros);
        }

        [Fact]
        public void CriarLayout_Deve_Retornar_Instancia_Quando_Valido()
        {
            Environment.SetEnvironmentVariable("RedicionarDestinatario", "false");
            Environment.SetEnvironmentVariable("EnderecoRedirecionamento", "hmongeral@mag.com.br");
            Environment.SetEnvironmentVariable("TelefoneRedirecionamento", "5521992612688");

            var dto = new
            {
                Id = "D123456",
                Dados = "{\"ok\":true}",
                Configuracao = new { APIEvento = $"APIEvent-{Guid.NewGuid()}" },
                Tags = new Dictionary<string, string> { ["k"] = "v" },
                Destinatario = "alguem@exemplo.com"
            };

            var msg = CriarMensagem(dto);

            var layout = Layout<ConfiguracaoJornada>.CriarLayout(msg, _logger.Object);

            Assert.NotNull(layout);
            Assert.Equal(dto.Id, layout.Id);
            Assert.Equal(dto.Dados, layout.Dados);
            Assert.Equal(dto.Destinatario, layout.Destinatario);
            Assert.Equal(dto.Configuracao.APIEvento, layout.Configuracao.APIEvento);
            Assert.Equal("v", layout.Tags["k"]);
        }

        [Fact]
        public void CriarLayout_QuandoRedicionarDestinatarioEmailQuandoForVerdadeiro_Valido()
        {
            Environment.SetEnvironmentVariable("RedicionarDestinatario", "true");
            Environment.SetEnvironmentVariable("EnderecoRedirecionamento", "hmongeral@mag.com.br");
            Environment.SetEnvironmentVariable("TelefoneRedirecionamento", "5521992612688");

            var dto = new
            {
                Id = "D123456",
                Dados = "{\"ok\":true}",
                Configuracao = new { APIEvento = $"APIEvent-{Guid.NewGuid()}" },
                Tags = new Dictionary<string, string> { ["k"] = "v" },
                Destinatario = "alguem@exemplo.com"
            };

            var msg = CriarMensagem(dto);

            var layout = Layout<ConfiguracaoJornada>.CriarLayout(msg, _logger.Object);

            Assert.NotNull(layout);
            Assert.Equal(dto.Id, layout.Id);
            Assert.Equal(dto.Dados, layout.Dados);
            Assert.Equal("hmongeral@mag.com.br", layout.Destinatario);
            Assert.Equal(dto.Configuracao.APIEvento, layout.Configuracao.APIEvento);
            Assert.Equal("v", layout.Tags["k"]);
        }


        [Fact]
        public void CriarLayout_QuandoRedicionarDestinatarioTelefoneQuandoForVerdadeiro_Valido()
        {
            Environment.SetEnvironmentVariable("RedicionarDestinatario", "true");
            Environment.SetEnvironmentVariable("EnderecoRedirecionamento", "hmongeral@mag.com.br");
            Environment.SetEnvironmentVariable("TelefoneRedirecionamento", "5521992612688");

            var dto = new
            {
                Id = "D123456",
                Dados = "{\"ok\":true}",
                Configuracao = new { APIEvento = $"APIEvent-{Guid.NewGuid()}" },
                Tags = new Dictionary<string, string> { ["k"] = "v" },
                Destinatario = "0021992612699"
            };

            var msg = CriarMensagem(dto);

            var layout = Layout<ConfiguracaoJornada>.CriarLayout(msg, _logger.Object);

            Assert.NotNull(layout);
            Assert.Equal(dto.Id, layout.Id);
            Assert.Equal(dto.Dados, layout.Dados);
            Assert.Equal("5521992612688", layout.Destinatario);
            Assert.Equal(dto.Configuracao.APIEvento, layout.Configuracao.APIEvento);
            Assert.Equal("v", layout.Tags["k"]);
        }

        [Fact]
        public void CriarLayout_RetornarValido_QuandoForTelefone8Digitos()
        {

            var dto = new
            {
                Id = "D123456",
                Dados = "{\"ok\":true}",
                Configuracao = new { APIEvento = $"APIEvent-{Guid.NewGuid()}" },
                Tags = new Dictionary<string, string> { ["k"] = "v" },
                Destinatario = "552182612699"
            };

            var msg = CriarMensagem(dto);

            var layout = Layout<ConfiguracaoJornada>.CriarLayout(msg, _logger.Object);

            Assert.NotNull(layout);
            Assert.Equal(dto.Id, layout.Id);
            Assert.Equal(dto.Dados, layout.Dados);
            Assert.Equal("5521992612688", layout.Destinatario);
            Assert.Equal(dto.Configuracao.APIEvento, layout.Configuracao.APIEvento);
            Assert.Equal("v", layout.Tags["k"]);
        }



        [Fact]
        public void CriarLayout_Deve_Lancar_JsonReaderException_Quando_Corpo_MalFormatado()
        {
            var bytes = Encoding.Default.GetBytes("{ invalid"); 
            var msg = ServiceBusModelFactory.ServiceBusReceivedMessage(body: new BinaryData(bytes));

            Assert.Throws<Newtonsoft.Json.JsonReaderException>(() =>
                Layout<ConfiguracaoJornada>.CriarLayout(msg, _logger.Object));
        }

        [Fact]
        public void CriarLayout_Deve_Lancar_ArgumentNullException_Quando_Layout_Invalido()
        {
            var dtoInvalido = new
            {
                Id = "X1",                           
                Dados = "\"string\"",                 
                Configuracao = new { APIEvento = "foo" }, 
                Tags = new Dictionary<string, string>(),  
                Destinatario = "destinatario-invalido"    
            };

            var msg = ServiceBusModelFactory.ServiceBusReceivedMessage(
                body: new BinaryData(Encoding.Default.GetBytes(JsonConvert.SerializeObject(dtoInvalido)))
            );

            var ex = Assert.Throws<ArgumentException>(() =>
                Layout<ConfiguracaoJornada>.CriarLayout(msg, _logger.Object));

            Assert.Equal("message", ex.ParamName);
            Assert.Contains("Id inválido: deve seguir o padrão 'D' + numérico (ex.: D523727292798).", ex.Message);
            Assert.Contains("Tags inválido: é necessário pelo menos um item.", ex.Message);
            Assert.Contains("Destinatário inválido: informe um e-mail válido ou celular no padrão '55DD9XXXXXXXX'.", ex.Message);
        }

        [Fact]
        public void CriarLayout_Deve_Lancar_ArgumentNullException_Quando_DestinatarioVazio()
        {
            var dtoInvalido = new
            {
                Id = "X1",
                Dados = "\"string\"",
                Configuracao = new { APIEvento = "foo" },
                Tags = new Dictionary<string, string>(),
                Destinatario = ""
            };

            var msg = ServiceBusModelFactory.ServiceBusReceivedMessage(
                body: new BinaryData(Encoding.Default.GetBytes(JsonConvert.SerializeObject(dtoInvalido)))
            );

            var ex = Assert.Throws<ArgumentException>(() =>
                Layout<ConfiguracaoJornada>.CriarLayout(msg, _logger.Object));

            Assert.Equal("message", ex.ParamName);
            Assert.Contains("Id inválido: deve seguir o padrão 'D' + numérico (ex.: D523727292798).", ex.Message);
            Assert.Contains("Tags inválido: é necessário pelo menos um item.", ex.Message);
            Assert.Contains("Destinatário inválido: informe um e-mail válido ou celular no padrão '55DD9XXXXXXXX'.", ex.Message);
        }

        [Fact]
        public void CriarLayout_Deve_Lancar_ArgumentNullException_Quando_DestinatarioForMaior254()
        {
            var dtoInvalido = new
            {
                Id = "X1",
                Dados = "\"string\"",
                Configuracao = new { APIEvento = "foo" },
                Tags = new Dictionary<string, string>(),
                Destinatario = "testefjdlkafdklsjlfksjlfksjflksfkjflsaflskdjflsakfjlskflkajsflfjlsakfdjlksdjflksjlfkjldfjalfdlsakdfjldksjflajflksjfdlkjlkfajfldsjflsfdlsjdfllkdsjflkjslkfkfdlfjlskjfklsafjlkjflssafdlksajfldksjfdljkfsjljdl@mag.dfisdfoisdfslfjslkdfjsadjflksjdflksfjlsdfdksaflksajfdlaskfdajlfjsflkjflsjflksjflasfdjlkjfksajfl.com.br"
            };

            var msg = ServiceBusModelFactory.ServiceBusReceivedMessage(
                body: new BinaryData(Encoding.Default.GetBytes(JsonConvert.SerializeObject(dtoInvalido)))
            );

            var ex = Assert.Throws<ArgumentException>(() =>
                Layout<ConfiguracaoJornada>.CriarLayout(msg, _logger.Object));

            Assert.Equal("message", ex.ParamName);
            Assert.Contains("Id inválido: deve seguir o padrão 'D' + numérico (ex.: D523727292798).", ex.Message);
            Assert.Contains("Tags inválido: é necessário pelo menos um item.", ex.Message);
            Assert.Contains("Destinatário inválido: informe um e-mail válido ou celular no padrão '55DD9XXXXXXXX'.", ex.Message);
        }


        [Fact]
        public void CriarLayout_Deve_Lancar_ArgumentNullException_QuandoContratoForInvalido()
        {
            var msg = ServiceBusModelFactory.ServiceBusReceivedMessage(
                body: new BinaryData(Encoding.Default.GetBytes(JsonConvert.SerializeObject(null)))
            );

            var ex = Assert.Throws<ArgumentException>(() =>
                Layout<ConfiguracaoJornada>.CriarLayout(msg, _logger.Object));

            Assert.Contains("O corpo da requisição está mal formatado", ex.Message);
        }
    }
}
