using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Util;
using Newtonsoft.Json.Linq;

namespace Mensageria.MarketingCloud.Jornada.Functions.Testes.Servicos.Util
{
    public sealed class JsonUtilTests
    {
        private static JObject BuildJson()
        {
            var json = @"
            {
              ""Cliente"": {
                ""Nome"": ""José da Silva"",
                ""Contato"": {
                  ""Preferencia"": ""Email"",
                  ""Endereço"": { ""Cidade"": ""São Paulo"", ""UF"": ""SP"" }
                }
              },
              ""items"": [
                { ""id"": 1, ""name"": ""alpha"" },
                { ""id"": 2, ""name"": ""bravo"" }
              ],
              ""MIXEDcase"": { ""VaLoR"": 123 },
              ""ArrayVazio"": [],
              ""ObjetoVazio"": {},
              ""Numero"": 42,
              ""Complexo"": { ""A"": { ""B"": [ { ""C"": ""ok"" } ] } }
            }";
            return JObject.Parse(json);
        }

        [Theory]
        [InlineData("Cliente.Nome", "José da Silva")]
        [InlineData("$.Cliente.Contato.Preferencia", "Email")]
        [InlineData("Cliente.Contato.Endereço.Cidade", "São Paulo")]
        [InlineData("items[0].id", "1")]
        [InlineData("items[1].name", "bravo")]
        [InlineData("$.items[1].name", "bravo")]
        [InlineData(".items[1].name", "bravo")]
        public void ObterValorPorjsonCaminho_EncontraValor_SegundoCaminho(string path, string esperado)
        {
            var json = BuildJson();
            var valor = json.BUSCAR(path);
            Assert.Equal(esperado, valor);
        }

        [Fact]
        public void ObterValorPorjsonCaminho_PodeRetornarJsonDeObjeto_QuandoSegmentoApontaParaObjeto()
        {
            var json = BuildJson();
            var raw = json.BUSCAR("Cliente.Contato.Endereço");
            Assert.Contains(@"""Cidade"": ""São Paulo""", raw);
            Assert.Contains(@"""UF"": ""SP""", raw);
            Assert.StartsWith("{", raw);
            Assert.EndsWith("}", raw);
        }

        [Fact]
        public void ObterValorPorjsonCaminho_PodeRetornarJsonDeArray()
        {
            var json = BuildJson();
            var raw = json.BUSCAR("items");
            Assert.StartsWith("[", raw);
            Assert.EndsWith("]", raw);
            Assert.Contains(@"""name"": ""alpha""", raw);
            Assert.Contains(@"""name"": ""bravo""", raw);
        }

        [Fact]
        public void ObterValorPorjsonCaminho_CaminhoAninhadoComArrayDentro_DeveFuncionar()
        {
            var json = BuildJson();
            var v = json.BUSCAR("Complexo.A.B[0].C");
            Assert.Equal("ok", v);
        }

        [Fact]
        public void ObterValorPorjsonCaminho_JsonNull_DeveLancarArgumentNullException()
        {
            JObject? json = null;

            var ex = Assert.Throws<ArgumentNullException>(() => json!.ObterValorPorJsonCaminho("Cliente.Nome"));
            Assert.Equal("json", ex.ParamName);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ObterValorPorjsonCaminho_PathVazioOuBranco_DeveLancarArgumentNullException(string? path)
        {
            var json = BuildJson();
            var ex = Assert.Throws<ArgumentNullException>(() => json.ObterValorPorJsonCaminho(path!));
            Assert.Equal("jsonCaminho", ex.ParamName);
            Assert.Contains("Parâmetro de busca não pode ser vazio", ex.Message);
        }

        [Theory]
        [InlineData("Cliente.Inexistente")]
        [InlineData("items[2].id")]
        [InlineData("items[0].inexistente")]
        [InlineData("Numero[0]")]
        [InlineData("ObjetoVazio.alguma")]
        [InlineData("ArrayVazio[0]")]
        public void ObterValorPorjsonCaminho_CaminhoNaoEncontrado_DeveLancarArgumentException(string caminho)
        {
            var json = BuildJson();
            var ex = Assert.Throws<ArgumentException>(() => json.ObterValorPorJsonCaminho(caminho));
            Assert.Equal("jsonCaminho", ex.ParamName);
            Assert.Contains("Propriedade não encontrada", ex.Message);
            Assert.Contains(caminho, ex.Message);
        }

        [Theory]
        [InlineData("Cliente.Nome", "Cliente.Nome")]
        [InlineData(".Cliente.Nome", "Cliente.Nome")]
        [InlineData("items[0].name", "items[0].name")]
        public void ObterValorPorjsonCaminho_NormalizaPrefixos_DolarEPonto(string entrada, string equivalente)
        {
            var json = BuildJson();
            var v1 = json.BUSCAR(entrada);
            var v2 = json.BUSCAR(equivalente);
            Assert.Equal(v2, v1);
        }

    }

    internal static class JsonTestHelpers
    {
        public static string BUSCAR(this JObject json, string caminho) =>
            JsonUtil.ObterValorPorJsonCaminho(json, caminho);
    }
}
