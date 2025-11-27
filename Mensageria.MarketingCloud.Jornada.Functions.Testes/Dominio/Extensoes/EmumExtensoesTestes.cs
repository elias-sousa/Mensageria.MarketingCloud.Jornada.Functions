using System.Reflection;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Extensoes;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.ObjetoValor;
using DescriptionAttribute = System.ComponentModel.DescriptionAttribute; 

namespace Mensageria.MarketingCloud.Jornada.Functions.Testes.Dominio.Extensoes
{
    public sealed class EnumExtensoesTests
    {
        private enum EnumSemDescricao
        {
            A = 0,
            B = 1
        }

        private enum EnumComDescricao
        {
            [Description("Primeiro")]
            A = 1,

            [Description("Segundo ⚙️")]
            B = 2
        }

        private enum EnumComDescricaoVazia
        {
            [Description("")]
            Vazio = 0
        }

        private enum EnumComAlias
        {
            [Description("Oficial")]
            Oficial = 1,

            [Description("Apelido")]
            Apelido = 2
        }

        [Flags]
        private enum EnumDeFlags
        {
            [Description("Flag A")]
            A = 1,

            [Description("Flag B")]
            B = 2,

            [Description("Flag C")]
            C = 4,

            [Description("A+B Nomeado")]
            AB = A | B
        }

        [Fact]
        public void ObterDescricao_Deve_Retornar_Descricao_Quando_Atributo_Presente()
        {
            var textoA = EnumComDescricao.A.ObterDescricao();
            var textoB = EnumComDescricao.B.ObterDescricao();

            Assert.Equal("Primeiro", textoA);
            Assert.Equal("Segundo ⚙️", textoB);
        }

        [Fact]
        public void ObterDescricao_Deve_Retornar_Nome_Quando_Nao_Ha_Descricao()
        {
            var texto = EnumSemDescricao.A.ObterDescricao();
            Assert.Equal("A", texto);
        }

        [Fact]
        public void ObterDescricao_Deve_Retornar_ToString_Quando_Valor_Invalido()
        {
            var invalido = (EnumSemDescricao)999;
            var texto = invalido.ObterDescricao();

            Assert.Equal("999", texto);
        }

        [Fact]
        public void ObterDescricao_Deve_Suportar_Caracteres_Especiais_Unicode()
        {
            var texto = EnumComDescricao.B.ObterDescricao();
            Assert.Equal("Segundo ⚙️", texto);
        }

        [Fact]
        public void ObterDescricao_Descricao_Vazia_Deve_Retornar_String_Vazia()
        {
            var texto = EnumComDescricaoVazia.Vazio.ObterDescricao();
            Assert.Equal(string.Empty, texto);
            Assert.True(texto.Length == 0);
        }

        [Fact]
        public void ObterDescricao_Com_Alias_Deve_Usar_Descricao_Do_Primeiro_Nome_Definido()
        {
            var texto = EnumComAlias.Apelido.ObterDescricao();
            Assert.Equal("Apelido", texto);
        }

        [Fact]
        public void ObterDescricao_Em_Flags_Simples_Deve_Retornar_Descricao_Do_Item()
        {
            var textoA = EnumDeFlags.A.ObterDescricao();
            var textoB = EnumDeFlags.B.ObterDescricao();

            Assert.Equal("Flag A", textoA);
            Assert.Equal("Flag B", textoB);
        }

        [Fact]
        public void ObterDescricao_Em_Flags_Combinacao_Nomeada_Deve_Retornar_Descricao_Da_Combinacao()
        {
            var textoABNomeado = EnumDeFlags.AB.ObterDescricao();
            Assert.Equal("A+B Nomeado", textoABNomeado);
        }

        [Fact]
        public void ObterDescricao_Em_Flags_Combinacao_Nao_Nomeada_Deve_Retornar_ToString_Com_Lista()
        {
            var combinacao = EnumDeFlags.A | EnumDeFlags.C; 
            var texto = combinacao.ObterDescricao();

            Assert.Equal("A, C", texto);
        }

        [Fact]
        public void ObterDescricao_Deve_Usar_Reflection_Para_Localizar_DescriptionAttribute()
        {
            var valor = EnumComDescricao.A;
            var type = valor.GetType();
            var name = Enum.GetName(type, valor);
            var field = type.GetField(name!);
            var attr = field!.GetCustomAttribute<DescriptionAttribute>();

            Assert.Equal("A", name);
            Assert.NotNull(field);
            Assert.NotNull(attr);
            Assert.Equal("Primeiro", attr!.Description);

            Assert.Equal(attr.Description, valor.ObterDescricao());
        }
    }
}