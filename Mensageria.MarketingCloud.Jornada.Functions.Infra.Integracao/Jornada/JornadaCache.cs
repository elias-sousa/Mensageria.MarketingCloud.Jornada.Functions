namespace Mensageria.MarketingCloud.Jornada.Functions.Infra.Integracao.Jornada
{
    public static class JornadaCache
    {
        private static string? _token = null;
        private static DateTime _dataExpiracaoToken = DateTime.MinValue;
        private const int _skewSegundos = 5;
        public static void SetarToken(string token, DateTime dataExpiracaoToken)
        {
            _token = token;
            _dataExpiracaoToken = dataExpiracaoToken;
        }

        public static async Task<string> ObterOuCriarTokenAsync(
            Func<Task<(string token, int expiraEmSegundos)>> tokenFactory)
        {
            bool precisaRenovar = string.IsNullOrEmpty(_token) || _dataExpiracaoToken <= DateTime.Now.AddSeconds(_skewSegundos);

            if (precisaRenovar)
            {
                var (novoToken, expiraEm) = await tokenFactory().ConfigureAwait(false);

                if (string.IsNullOrWhiteSpace(novoToken) || expiraEm <= 0)
                    throw new InvalidOperationException("Falha ao obter token do Marketing Cloud");

                SetarToken(novoToken, DateTime.Now.AddSeconds(expiraEm));
            }

            return _token!;
        }
    }
}
