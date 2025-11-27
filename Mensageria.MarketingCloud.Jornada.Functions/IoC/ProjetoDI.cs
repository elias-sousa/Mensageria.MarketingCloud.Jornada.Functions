using Mensageria.MarketingCloud.Jornada.Functions.Dominio.DTO;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Interfaces;
using Mensageria.MarketingCloud.Jornada.Functions.Infra.Integracao.Jornada;
using Mensageria.MarketingCloud.Jornada.Functions.Servicos.Servico;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mensageria.MarketingCloud.Jornada.Functions.IoC
{
    public static class ProjetoDI
    {
        public static void AddDependencyInjectionProjeto(this IServiceCollection services)
        {
            services.AddScoped<IConfiguracaoAmbiente, ConfiguracaoAmbiente>();
            services.AddScoped<IJornadaIntegracao, JornadaIntegracao>();
            services.AddScoped<IJornadaServico, JornadaServico>();
        }
    }
}
