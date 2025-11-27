namespace Mensageria.MarketingCloud.Jornada.Functions.Dominio.Extensoes
{
    public static class StringExtensoes
    {
        public static string? Truncar(this string? valor, int max)
        {
            if (string.IsNullOrEmpty(valor))
                return valor;

            if (valor.Length <= max)
                return valor;

            return string.Concat(valor.AsSpan(0, max), "...");
        }
    }
}
