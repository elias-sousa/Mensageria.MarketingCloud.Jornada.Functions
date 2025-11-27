using System.Text.Json;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.DTO;

namespace Mensageria.MarketingCloud.Jornada.Functions.Testes.Dominio.DTO
{
    public class CredencialTestes
    {
        [Fact]
        public void Propriedades_Iniciais_Devem_Ser_Nulas()
        {
            var c = new Credencial();
            Assert.Null(c.Grant_type);
            Assert.Null(c.Client_id);
            Assert.Null(c.Client_secret);
        }

        [Fact]
        public void CriarCredencialCliente_Deve_Preencher_Propriedades()
        {
            var c = Credencial.CriarCredencialCliente("id-123", "sec-456");
            Assert.Equal("client_credentials", c.Grant_type);
            Assert.Equal("id-123", c.Client_id);
            Assert.Equal("sec-456", c.Client_secret);
        }

        [Theory]
        [InlineData("", "x")]
        [InlineData("x", "")]
        [InlineData("", "")]
        public void CriarCredencialCliente_Deve_Preservar_Strings_Vazias(string id, string secret)
        {
            var c = Credencial.CriarCredencialCliente(id, secret);
            Assert.Equal("client_credentials", c.Grant_type);
            Assert.Equal(id, c.Client_id);
            Assert.Equal(secret, c.Client_secret);
        }

        [Fact]
        public void Pode_Alterar_Propriedades_Apos_Criacao()
        {
            var c = Credencial.CriarCredencialCliente("a", "b");
            c.Grant_type = "gt";
            c.Client_id = "id2";
            c.Client_secret = "sec2";
            Assert.Equal("gt", c.Grant_type);
            Assert.Equal("id2", c.Client_id);
            Assert.Equal("sec2", c.Client_secret);
        }

        [Fact]
        public void Serializacao_SystemTextJson_Web_Deve_Ser_CamelCase_Com_Underscore()
        {
            var c = Credencial.CriarCredencialCliente("id-xyz", "sec-xyz");
            var json = JsonSerializer.Serialize(c, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            Assert.Contains(@"""grant_type"":""client_credentials""", json);
            Assert.Contains(@"""client_id"":""id-xyz""", json);
            Assert.Contains(@"""client_secret"":""sec-xyz""", json);
            Assert.DoesNotContain("Grant_type", json);
            Assert.DoesNotContain("Client_id", json);
            Assert.DoesNotContain("Client_secret", json);
        }

        [Fact]
        public void Serializacao_SystemTextJson_Web_Com_Nulos()
        {
            var c = new Credencial { Grant_type = null, Client_id = null, Client_secret = null };
            var json = JsonSerializer.Serialize(c, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            Assert.Contains(@"""grant_type"":null", json);
            Assert.Contains(@"""client_id"":null", json);
            Assert.Contains(@"""client_secret"":null", json);
        }
    }
}
