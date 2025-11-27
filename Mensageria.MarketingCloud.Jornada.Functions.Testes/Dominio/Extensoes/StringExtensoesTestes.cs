using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Extensoes;

namespace Mensageria.MarketingCloud.Jornada.Functions.Testes.Dominio.Extensoes
{
    public class StringExtensoesTestes
    {
        [Fact]
        public void Truncar_Deve_Retornar_Nulo_Quando_Entrada_Nula()
        {
            string? valor = null;
            var r = valor.Truncar(5);
            Assert.Null(r);
        }

        [Fact]
        public void Truncar_Deve_Retornar_Vazio_Quando_Entrada_Vazia()
        {
            var r = string.Empty.Truncar(5);
            Assert.Equal(string.Empty, r);
        }

        [Theory]
        [InlineData("a", 1)]
        [InlineData("abc", 3)]
        [InlineData("teste", 10)]
        public void Truncar_Nao_Deve_Truncar_Quando_Tamanho_Menor_Ou_Igual_Max(string valor, int max)
        {
            var r = valor.Truncar(max);
            Assert.Equal(valor, r);
        }

        [Theory]
        [InlineData("abcdef", 5, "abcde...")]
        [InlineData("abcdef", 1, "a...")]
        [InlineData("ab", 1, "a...")]
        [InlineData("loremipsum", 0, "...")]
        public void Truncar_Deve_Truncar_Quando_Tamanho_Maior_Que_Max(string valor, int max, string esperado)
        {
            var r = valor.Truncar(max);
            Assert.Equal(esperado, r);
            Assert.Equal(esperado.Length, (max + 3));
        }

        [Theory]
        [InlineData(" ", 1, " ")]
        [InlineData("  ", 1, " ...")]
        [InlineData("  ", 0, "...")]
        public void Truncar_Com_Espacos_Brancos(string valor, int max, string esperado)
        {
            var r = valor.Truncar(max);
            Assert.Equal(esperado, r);
        }

        [Fact]
        public void Truncar_Deve_Lancar_Quando_Max_Negativo()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => "abc".Truncar(-1));
        }

        [Fact]
        public void Truncar_Max_Maior_Que_Tamanho_Deve_Manter_Valor()
        {
            var valor = "dados";
            var r = valor.Truncar(int.MaxValue);
            Assert.Equal(valor, r);
        }

        [Theory]
        [InlineData("linha\nquebra", 5, "linha...")]
        [InlineData("linha\r\nquebra", 5, "linha...")]
        public void Truncar_Com_Quebra_De_Linha(string valor, int max, string esperado)
        {
            var r = valor.Truncar(max);
            Assert.Equal(esperado, r);
        }

        [Fact]
        public void Truncar_Com_Texto_Muito_Grande()
        {
            var valor = new string('x', 10_000);
            var r = valor.Truncar(100);
            Assert.Equal(103, r!.Length);
            Assert.StartsWith(new string('x', 100), r);
            Assert.EndsWith("...", r);
        }

        [Fact]
        public void Truncar_Com_Texto_De_Tamanho_Exato()
        {
            var valor = new string('a', 50);
            var r = valor.Truncar(50);
            Assert.Equal(valor, r);
        }
    }
}
