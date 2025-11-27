using Azure.Messaging.ServiceBus;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Util;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Mensageria.MarketingCloud.Jornada.Functions.Dominio.Modelo
{
    public partial class Layout<T> where T : class, new()
    {
        [GeneratedRegex(@"^D\d+$", RegexOptions.CultureInvariant)]
        private static partial Regex IdRegex();

        [GeneratedRegex(@"^55([1-9]\d)(?:9\d{8}|[6-9]\d{7})$", RegexOptions.CultureInvariant)]
        private static partial Regex TelefoneBRRegex();

        [GeneratedRegex("\\D", RegexOptions.CultureInvariant)]
        private static partial Regex NaoDigitoRegex();
        [GeneratedRegex(@"^(?!\.)(?!.*\.\.)[A-Za-z0-9._+\-]{1,64}(?<!\.)$", RegexOptions.CultureInvariant)]
        private static partial Regex LocalRegex();

        [GeneratedRegex(@"^(?=.{1,253}$)(?!.*\.\.)(?:[A-Za-z0-9](?:[A-Za-z0-9\-]{0,61}[A-Za-z0-9])\.)+[A-Za-z]{2,}$",
            RegexOptions.CultureInvariant)]
        private static partial Regex DominioRegex();


        [GeneratedRegex(@"\s", RegexOptions.CultureInvariant)]
        private static partial Regex EspacoBrancoRegex();

        public string Id { get; set; } = string.Empty;
        public string Dados { get; set; } = string.Empty;
        public T Configuracao { get; set; } = new();
        public Dictionary<string, string> Tags { get; set; } = [];
        public string Destinatario { get; set; } = string.Empty;

        public static Layout<T> CriarLayout(ServiceBusReceivedMessage message, ILogger logger)
        {
            var messageBytes = message.Body.ToArray();
            var messageBody = Encoding.UTF8.GetString(messageBytes);

            var layout = JsonConvert.DeserializeObject<Layout<T>>(messageBody);
          
            if (layout is null)
                throw new ArgumentException("O corpo da requisição está mal formatado!", nameof(message));

            layout.Destinatario = TratarDestinatario(layout.Destinatario);

            var erros = ValidarValores(layout);

            if (erros.Count != 0)
            {
                var errosEmTexto = string.Join("; ", erros);

                logger.LogWarning("Falha ao validar layout: {Erros}", errosEmTexto);

                throw new ArgumentException(errosEmTexto, nameof(message));
            }

            return layout;
        }

        private static string TratarDestinatario(string destinatario)
        {
            if (string.IsNullOrWhiteSpace(destinatario)) return string.Empty;

            if (destinatario.Contains('@'))
                return destinatario.Trim();
            else
            {
                var telefoneCelular = NaoDigitoRegex().Replace(destinatario, string.Empty);

                if (telefoneCelular.StartsWith("00"))
                    telefoneCelular = telefoneCelular[2..];

                if (!telefoneCelular.StartsWith("55"))
                    telefoneCelular = "55" + telefoneCelular;

                return telefoneCelular;
            }
        }

        public static List<string> ValidarValores(Layout<T> layout)
        {
            var listaErros = new List<string>();
            string mensagem = string.Empty;

            if (!EhIdValido(layout.Id))
                listaErros.Add("Id inválido: deve seguir o padrão 'D' + numérico (ex.: D523727292798).");

            if (!EhJsonValido(layout.Dados, out mensagem))
                listaErros.Add(mensagem);

            if (!EhTagValido(layout.Tags))
                listaErros.Add("Tags inválido: é necessário pelo menos um item.");

            if (!EhEmailOuTelefoneValido(layout.Destinatario))
            {
                listaErros.Add("Destinatário inválido: informe um e-mail válido ou celular no padrão '55DD9XXXXXXXX'.");
            }
            if (layout.Configuracao is null)
            {
                listaErros.Add("Configuração inválida: não pode ser nulo.");
            }
            else if (layout.Configuracao is ConfiguracaoJornada cfg)
            {
                listaErros.AddRange(ConfiguracaoJornada.ValidarValores(cfg));
            }

            return listaErros;
        }

        public static Dictionary<string, dynamic> ObterModeloDadosJornada(
         Layout<ConfiguracaoJornada> layout)
        {
            JObject json = JObject.Parse(layout.Dados);

            var dados = new Dictionary<string, dynamic>
            {
                { "Id", layout.Id }
            };

            if (layout.Destinatario.Contains('@'))
                dados.Add("Email", layout.Destinatario);
            else
                dados.Add("Phone", layout.Destinatario);

            foreach (var kv in layout.Tags)
            {
                var valor = JsonUtil.ObterValorPorJsonCaminho(json, kv.Value);
                dados.Add(kv.Key, valor);
            }

            return dados;
        }

        private static bool EhEmailOuTelefoneValido(string? destinatario)
        {
            if (string.IsNullOrWhiteSpace(destinatario)) return false;

            if (destinatario.Contains('@'))
            {

                if (destinatario.Length > 254)
                    return false;

                if (EspacoBrancoRegex().IsMatch(destinatario))
                    return false;

                var atIndex = destinatario.IndexOf('@');
                if (atIndex <= 0 || atIndex != destinatario.LastIndexOf('@'))
                    return false;

                var local = destinatario[..atIndex];
                var dominio = destinatario[(atIndex + 1)..];

                if (!LocalRegex().IsMatch(local))
                    return false;

                if (!DominioRegex().IsMatch(dominio))
                    return false;

                return true;
            }
            else
            {
                var telefoneCelular = NaoDigitoRegex().Replace(destinatario, string.Empty);
                return TelefoneBRRegex().IsMatch(telefoneCelular);
            }
        }

        private static bool EhJsonValido(string? dados, out string mensagem)
        {
            if (string.IsNullOrWhiteSpace(dados))
            {
                mensagem = "Dados inválido: não pode ser vazio.";
                return false;
            }
            else
            {
                try
                {
                    var token = JToken.Parse(dados);
                    if (token is not JObject && token is not JArray)
                    {
                        mensagem = "Dados inválido: deve ser um objeto ou array JSON.";
                        return false;
                    }
                    mensagem = string.Empty;
                    return true;
                }
                catch (JsonReaderException)
                {
                    mensagem = "Dados inválido: JSON malformado.";
                    return false;
                }
            }
        }

        private static bool EhIdValido(string? id)
        {
            return !string.IsNullOrWhiteSpace(id) && IdRegex().IsMatch(id.Trim());
        }

        private static bool EhTagValido(Dictionary<string, string>? tag)
        {
            if (tag is null || tag.Count == 0)
                return false;

            foreach (var kv in tag)
            {
                if (string.IsNullOrWhiteSpace(kv.Key))
                    return false;

                if (string.IsNullOrWhiteSpace(kv.Value))
                    return false;
            }

            return true;
        }

    }
}
