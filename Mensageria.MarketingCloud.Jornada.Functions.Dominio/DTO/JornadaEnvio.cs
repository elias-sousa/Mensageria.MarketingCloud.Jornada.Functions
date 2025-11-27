namespace Mensageria.MarketingCloud.Jornada.Functions.Dominio.DTO
{
    public class JornadaEnvio
    {
        public JornadaEnvio(string contactKey, Dictionary<string, dynamic> data, string eventDefinitionKey, string status)
        {
            ContactKey = contactKey;
            Data = data;
            EventDefinitionKey = eventDefinitionKey;
            Status = status;
        }

        public string ContactKey { get; set; } 
        public Dictionary<string, dynamic> Data { get; set; }  
        public string EventDefinitionKey { get; set; } 
        public string Status { get; set; } 

    }
}
