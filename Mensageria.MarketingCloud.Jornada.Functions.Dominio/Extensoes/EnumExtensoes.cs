using System.ComponentModel;
using System.Reflection;

namespace Mensageria.MarketingCloud.Jornada.Functions.Dominio.Extensoes
{
    public static class EnumExtensoes
    {
        public static string ObterDescricao(this Enum valor)
        {
            var type = valor.GetType();
            var name = Enum.GetName(type, valor);
            if (name is null) return valor.ToString();

            var field = type.GetField(name);
            var attr = field!.GetCustomAttribute<DescriptionAttribute>();
            return attr?.Description ?? name; 
        }
    }
}
