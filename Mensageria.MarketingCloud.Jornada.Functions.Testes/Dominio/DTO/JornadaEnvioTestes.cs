using Mensageria.MarketingCloud.Jornada.Functions.Dominio.DTO;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.ObjetoValor;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Extensoes;
using Newtonsoft.Json;

namespace Documento.Jornada.Functions.Testes.Dominio.DTO
{
    public class JornadaEnvioTestes
    {
        private static Dictionary<string, dynamic> CriarDadosBasicos() =>
        new()
        {
            ["str"] = "valor",
            ["int"] = 42,
            ["bool"] = true
        };

        [Fact]
        public void Construtor_Deve_Preencher_Propriedades()
        {
            var dados = CriarDadosBasicos();
            var status = StatusJornada.Ativo.ObterDescricao();
            var sut = new JornadaEnvio("ck-1", dados, "APIEvent-123", status);
            Assert.Equal("ck-1", sut.ContactKey);
            Assert.Same(dados, sut.Data);
            Assert.Equal("APIEvent-123", sut.EventDefinitionKey);
            Assert.Equal(status, sut.Status);
        }

        [Fact]
        public void Propriedades_Podem_Ser_Modificadas_Apos_Criacao()
        {
            var sut = new JornadaEnvio("c1", [], "E1", "S1")
            {
                ContactKey = "c2",
                EventDefinitionKey = "E2",
                Status = "S2"
            };
            sut.Data["k"] = 1;
            Assert.Equal("c2", sut.ContactKey);
            Assert.Equal("E2", sut.EventDefinitionKey);
            Assert.Equal("S2", sut.Status);
            Assert.Equal(1, (int)sut.Data["k"]);
        }

        [Fact]
        public void SerializacaoJson_Deve_Manter_Campos()
        {
            var sut = new JornadaEnvio(
                "contato-xyz",
                new Dictionary<string, dynamic> { ["A"] = "B", ["C"] = 123, ["D"] = true },
                "APIEvent-abc",
                "Active");

            var json = JsonConvert.SerializeObject(sut);
            Assert.Contains("\"ContactKey\":\"contato-xyz\"", json);
            Assert.Contains("\"EventDefinitionKey\":\"APIEvent-abc\"", json);
            Assert.Contains("\"Status\":\"Active\"", json);
            Assert.Contains("\"Data\":{\"A\":\"B\",\"C\":123,\"D\":true}", json.Replace(" ", ""));
        }

        [Fact]
        public void Deve_Permitir_Data_Vazia()
        {
            var sut = new JornadaEnvio("c", [], "E", "S");
            Assert.Empty(sut.Data);
            var json = JsonConvert.SerializeObject(sut);
            Assert.Contains("\"Data\":{}", json.Replace(" ", ""));
        }

        [Fact]
        public void Data_Deve_Manter_Aliasing()
        {
            var dados = new Dictionary<string, dynamic> { ["k1"] = 1 };
            var sut = new JornadaEnvio("c", dados, "E", "S");
            dados["k2"] = 2;
            Assert.True(sut.Data.ContainsKey("k2"));
            sut.Data["k3"] = 3;
            Assert.True(dados.ContainsKey("k3"));
            Assert.Same(dados, sut.Data);
        }

        [Fact]
        public void Status_Com_Descricao_Do_Enum()
        {
            var ativo = StatusJornada.Ativo.ObterDescricao();
            var sut = new JornadaEnvio("c", [], "E", ativo);
            Assert.Equal(ativo, sut.Status);
        }
    }
}
