using Mensageria.MarketingCloud.Jornada.Functions.Dominio.ObjetoValor;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Extensoes;
using System.ComponentModel;
using System.Reflection;

namespace Mensageria.MarketingCloud.Jornada.Functions.Testes.Dominio.Enums
{
    public class StatusJornadaTestes
    {
        private enum EnumSemDescricao
        {
            Valor
        }

        [Fact]
        public void Deve_Conter_Valor_Ativo()
        {
            var valores = Enum.GetValues(typeof(StatusJornada)).Cast<StatusJornada>().ToArray();
            Assert.Contains(StatusJornada.Ativo, valores);
            Assert.Single(valores);
        }

        [Fact]
        public void TipoBase_Deve_Ser_Int32()
        {
            Assert.Equal(typeof(int), Enum.GetUnderlyingType(typeof(StatusJornada)));
        }

        [Fact]
        public void ToString_De_Ativo_Deve_Ser_Nome_Ativo()
        {
            Assert.Equal("Ativo", StatusJornada.Ativo.ToString());
        }

        [Fact]
        public void Valor_Numerico_Padrao_De_Ativo_Deve_Ser_Zero()
        {
            Assert.Equal(0, Convert.ToInt32(StatusJornada.Ativo));
        }

        [Fact]
        public void Ativo_Deve_Ter_Descricao_Active()
        {
            var membro = typeof(StatusJornada).GetMember(nameof(StatusJornada.Ativo)).FirstOrDefault();
            var attr = membro!.GetCustomAttribute<DescriptionAttribute>();
            Assert.NotNull(attr);
            Assert.Equal("Active", attr!.Description);
            Assert.NotEqual(nameof(StatusJornada.Ativo), attr.Description);
        }

        [Fact]
        public void ObterDescricaoOuNome_Deve_Retornar_Descricao_Quando_Existir()
        {
            var texto = StatusJornada.Ativo.ObterDescricao();
            Assert.Equal("Active", texto);
        }

        [Fact]
        public void ObterDescricaoOuNome_Deve_Cair_No_Nome_Quando_Nao_Existir_Descricao()
        {
            var valor = EnumSemDescricao.Valor;
            var texto = valor.ObterDescricao();
            Assert.Equal("Valor", texto);
        }

        [Fact]
        public void EhDefinido_Deve_Retornar_Verdadeiro_Para_Ativo_E_Falso_Para_Valor_Invalido()
        {
            Assert.True(Enum.IsDefined(typeof(StatusJornada), StatusJornada.Ativo));
            Assert.False(Enum.IsDefined(typeof(StatusJornada), 99));
        }

        [Fact]
        public void Analisar_Deve_Interpretar_Pelo_Nome()
        {
            var ok = Enum.TryParse<StatusJornada>("Ativo", ignoreCase: false, out var valor);
            Assert.True(ok);
            Assert.Equal(StatusJornada.Ativo, valor);
        }

        [Theory]
        [InlineData("ativo")]
        [InlineData("ATIVO")]
        public void Analisar_Com_IgnorarMaiusculasMinusculas_Deve_Funcionar(string entrada)
        {
            var ok = Enum.TryParse<StatusJornada>(entrada, ignoreCase: true, out var valor);
            Assert.True(ok);
            Assert.Equal(StatusJornada.Ativo, valor);
        }

        [Fact]
        public void Analisar_Deve_Falhar_Para_Nome_Desconhecido()
        {
            var ok = Enum.TryParse<StatusJornada>("Inexistente", ignoreCase: true, out var _);
            Assert.False(ok);
        }

        [Fact]
        public void Nao_Deve_Ter_Atributo_Flags()
        {
            var temFlags = typeof(StatusJornada).GetCustomAttribute<FlagsAttribute>() != null;
            Assert.False(temFlags);
        }

        [Fact]
        public void Campo_Ativo_Deve_Ter_Exatamente_Um_Atributo_Descricao()
        {
            var membro = typeof(StatusJornada).GetMember(nameof(StatusJornada.Ativo)).First();
            var attrs = membro.GetCustomAttributes(typeof(DescriptionAttribute), inherit: false);
            Assert.Single(attrs);
        }
    }
}
