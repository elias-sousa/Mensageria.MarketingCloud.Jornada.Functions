using Mensageria.MarketingCloud.Jornada.Functions.Infra.Integracao.Jornada;
[assembly: CollectionBehavior(DisableTestParallelization = true)]
namespace Mensageria.MarketingCloud.Jornada.Functions.Testes.Servicos.Jornada
{
   
    public class JornadaCacheTestes
    {
        private static Task<(string token, int expiraEmSegundos)> FactoryValida(string token, int expiraEmSegundos)
        => Task.FromResult((token, expiraEmSegundos));

        private static Func<Task<(string token, int expiraEmSegundos)>> FactoryValidaFunc(string token, int expiraEmSegundos)
            => () => FactoryValida(token, expiraEmSegundos);

        private static Func<Task<(string token, int expiraEmSegundos)>> FactoryTokenInvalido(string token, int expiraEmSegundos)
            => () => Task.FromResult((token, expiraEmSegundos));

        private static Func<Task<(string token, int expiraEmSegundos)>> FactoryLanca(Exception ex)
            => () => Task.FromException<(string token, int expiraEmSegundos)>(ex);

        private static void SetTokenExpirado()
            => JornadaCache.SetarToken("qualquer", DateTime.MinValue);

        [Fact]
        public async Task Deve_Gerar_Token_Quando_Nao_Ha_Token()
        {
            SetTokenExpirado();
            var r = await JornadaCache.ObterOuCriarTokenAsync(FactoryValidaFunc("tok-1", 60));
            Assert.Equal("tok-1", r);
        }

        [Fact]
        public async Task Deve_Usar_Token_Do_Cache_Quando_Nao_Expirado_E_Fora_Do_Skew()
        {
            var futuro = DateTime.Now.AddSeconds(100);
            JornadaCache.SetarToken("tok-cache", futuro);
            int chamadas = 0;
            var r = await JornadaCache.ObterOuCriarTokenAsync(() =>
            {
                Interlocked.Increment(ref chamadas);
                return Task.FromResult(("novo", 10));
            });
            Assert.Equal("tok-cache", r);
            Assert.Equal(0, chamadas);
        }

        [Fact]
        public async Task Deve_Renovar_Token_Quando_Expirado()
        {
            JornadaCache.SetarToken("antigo", DateTime.Now.AddSeconds(-1));
            var r = await JornadaCache.ObterOuCriarTokenAsync(FactoryValidaFunc("tok-novo", 30));
            Assert.Equal("tok-novo", r);
        }

        [Fact]
        public async Task Deve_Renovar_Token_Quando_Em_Skew()
        {
            JornadaCache.SetarToken("quase-expira", DateTime.Now.AddSeconds(4));
            var r = await JornadaCache.ObterOuCriarTokenAsync(FactoryValidaFunc("tok-renovado", 50));
            Assert.Equal("tok-renovado", r);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Deve_Lancar_Quando_Token_Retornado_For_Vazio_Ou_Espaco(string invalido)
        {
            SetTokenExpirado();
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                JornadaCache.ObterOuCriarTokenAsync(FactoryTokenInvalido(invalido, 30)));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task Deve_Lancar_Quando_ExpiraEmSegundos_For_Nao_Positivo(int expira)
        {
            SetTokenExpirado();
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                JornadaCache.ObterOuCriarTokenAsync(FactoryTokenInvalido("tok", expira)));
        }

        [Fact]
        public async Task Deve_Preservar_Cache_Quando_Factory_Devolver_Invalido()
        {
            JornadaCache.SetarToken("valido", DateTime.Now.AddSeconds(100));

            int chamadas = 0;
            Task<(string token, int expiraEmSegundos)> factoryInvalido()
            {
                Interlocked.Increment(ref chamadas);
                return Task.FromResult(("", 10));
            }

            Exception? ex = await Record.ExceptionAsync(() => JornadaCache.ObterOuCriarTokenAsync(factoryInvalido));

            Assert.Null(ex);
            Assert.Equal(0, chamadas);

            var r = await JornadaCache.ObterOuCriarTokenAsync(() => Task.FromResult(("ok", 10)));
            Assert.Equal("valido", r);
        }

        [Fact]
        public async Task Deve_Propagar_Excecao_Do_Factory()
        {
            SetTokenExpirado();
            var esperado = new ApplicationException("falha externa");
            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
                JornadaCache.ObterOuCriarTokenAsync(FactoryLanca(esperado)));
            Assert.Equal("falha externa", ex.Message);
        }

        [Fact]
        public async Task Deve_Atribuir_Data_Expiracao_Corretamente_Apos_Renovar()
        {
            SetTokenExpirado();
            var antes = DateTime.Now;
            var r = await JornadaCache.ObterOuCriarTokenAsync(FactoryValidaFunc("tok-timed", 2));
            Assert.Equal("tok-timed", r);
            await Task.Delay(2500);
            var r2 = await JornadaCache.ObterOuCriarTokenAsync(FactoryValidaFunc("tok-novissimo", 60));
            Assert.Equal("tok-novissimo", r2);
        }

        [Fact]
        public async Task Nao_Deve_Chamar_Factory_Quando_Token_Valido_E_Fora_Do_Skew()
        {
            JornadaCache.SetarToken("fixo", DateTime.Now.AddSeconds(20));
            int chamadas = 0;
            var r = await JornadaCache.ObterOuCriarTokenAsync(() =>
            {
                Interlocked.Increment(ref chamadas);
                return Task.FromResult(("x", 10));
            });
            Assert.Equal("fixo", r);
            Assert.Equal(0, chamadas);
        }

        [Fact]
        public async Task Nao_Deve_Chamar_Factory_Quando_Token_Vazio()
        {
            JornadaCache.SetarToken("", DateTime.Now.AddSeconds(200));
            int chamadas = 0;
            var r = await JornadaCache.ObterOuCriarTokenAsync(() =>
            {
                Interlocked.Increment(ref chamadas);
                return Task.FromResult(("x", 10));
            });
            Assert.Equal("x", r);
            Assert.Equal(1, chamadas);
        }

        [Fact]
        public async Task Deve_Chamar_Factory_Apenas_Quando_Precisar_Renovar()
        {
            JornadaCache.SetarToken("t1", DateTime.Now.AddSeconds(100));
            int chamadas = 0;
            Task<(string token, int exp)> factory()
            {
                Interlocked.Increment(ref chamadas);
                return Task.FromResult(($"t{chamadas + 1}", 100));
            }
            var r1 = await JornadaCache.ObterOuCriarTokenAsync((Func<Task<(string token, int exp)>>)factory);
            Assert.Equal("t1", r1);
            JornadaCache.SetarToken("tcurto", DateTime.Now.AddSeconds(1));
            await Task.Delay(1100);
            var r2 = await JornadaCache.ObterOuCriarTokenAsync((Func<Task<(string token, int exp)>>)factory);
            Assert.Equal("t2", r2);
            Assert.Equal(1, chamadas);
        }
    }
}
