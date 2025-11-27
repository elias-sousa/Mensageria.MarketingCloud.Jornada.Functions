namespace Mensageria.MarketingCloud.Jornada.Functions.Dominio.DTO
{
    public class Credencial
    {
        public string? Grant_type { get; set; }
        public string? Client_id { get; set; }
        public string? Client_secret { get; set; }


        public static Credencial CriarCredencialCliente(string clientId, string clientSecret)
        {
            var cliente = new Credencial
            {
                Grant_type = "client_credentials",
                Client_id = clientId,
                Client_secret = clientSecret
            };
            return cliente;
        }
    }
}
