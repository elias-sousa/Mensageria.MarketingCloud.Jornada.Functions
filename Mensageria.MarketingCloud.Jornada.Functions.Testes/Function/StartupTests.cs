using System.Globalization;
using Microsoft.Azure.Functions.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.DTO;
using Mensageria.MarketingCloud.Jornada.Functions.Dominio.Interfaces;
using Mensageria.MarketingCloud.Jornada.Functions;

namespace Documento.Jornada.Functions.Testes.Function
{
    public sealed class TestFunctionsHostBuilder : IFunctionsHostBuilder
    {
        public IServiceCollection Services { get; } = new ServiceCollection();
    }

    public class StartupTests
    {
        private static (ServiceProvider sp, IServiceCollection sc) BuildProviderFromStartup()
        {
            var builder = new TestFunctionsHostBuilder();
            var startup = new Startup();
            startup.Configure(builder);
            var sp = builder.Services.BuildServiceProvider(validateScopes: true);
            return (sp, builder.Services);
        }

        [Fact]
        public void Configure_DeveRegistrarServicosBasicos()
        {
            var (sp, _) = BuildProviderFromStartup();

            var logger = sp.GetService<ILogger<Startup>>();
            var httpFactory = sp.GetService<IHttpClientFactory>();
            var httpAccessor = sp.GetService<Microsoft.AspNetCore.Http.IHttpContextAccessor>();

            Assert.NotNull(logger);
            Assert.NotNull(httpFactory);
            Assert.NotNull(httpAccessor);
        }

        [Fact]
        public void Configure_DeveAdicionarProvidersDeLogging_ConsoleEDebug()
        {
            var (sp, _) = BuildProviderFromStartup();

            var providers = sp.GetServices<ILoggerProvider>().ToList();
            Assert.True(providers.Count > 0, "Nenhum ILoggerProvider registrado.");

            var hasConsole = providers.Any(p => p.GetType().FullName?.Contains("ConsoleLoggerProvider", StringComparison.OrdinalIgnoreCase) == true);
            var hasDebug = providers.Any(p => p.GetType().FullName?.Contains("DebugLoggerProvider", StringComparison.OrdinalIgnoreCase) == true);

            Assert.True(hasConsole, "ConsoleLoggerProvider não encontrado.");
            Assert.True(hasDebug, "DebugLoggerProvider não encontrado.");
        }

        [Fact]
        public void Configure_DeveRegistrarOptionsInfrastructure()
        {
            var (sp, _) = BuildProviderFromStartup();

            var opt = sp.GetService<IOptions<ConfiguracaoAmbiente>>();
            Assert.NotNull(opt);
            Assert.NotNull(opt!.Value);
        }

        [Fact]
        public void Configure_DeveRegistrarServicosScoped()
        {
            var (_, sc) = BuildProviderFromStartup();

            ServiceDescriptor? Find(Type t) => sc.FirstOrDefault(d => d.ServiceType == t);

            var d1 = Find(typeof(IConfiguracaoAmbiente));
            var d2 = Find(typeof(IJornadaServico));
            var d3 = Find(typeof(IJornadaIntegracao));

            Assert.NotNull(d1);
            Assert.NotNull(d2);
            Assert.NotNull(d3);

            Assert.Equal(ServiceLifetime.Scoped, d1!.Lifetime);
            Assert.Equal(ServiceLifetime.Scoped, d2!.Lifetime);
            Assert.Equal(ServiceLifetime.Scoped, d3!.Lifetime);

            Assert.NotNull(d1.ImplementationType);
            Assert.NotNull(d2.ImplementationType);
            Assert.NotNull(d3.ImplementationType);

            Assert.Equal("ConfiguracaoAmbiente", d1.ImplementationType!.Name);
            Assert.Equal("JornadaServico", d2.ImplementationType!.Name);
            Assert.Equal("JornadaIntegracao", d3.ImplementationType!.Name);
        }

        [Fact]
        public void Scoped_InstanciasDevemSerIguaisDentroDoMesmoEscopo_E_DiferentesEntreEscopos()
        {
            var (sp, _) = BuildProviderFromStartup();

            using var scope1 = sp.CreateScope();
            using var scope2 = sp.CreateScope();

            var s1_a = scope1.ServiceProvider.GetRequiredService<IJornadaServico>();
            var s1_b = scope1.ServiceProvider.GetRequiredService<IJornadaServico>();
            var s2_a = scope2.ServiceProvider.GetRequiredService<IJornadaServico>();

            Assert.Same(s1_a, s1_b);
            Assert.NotSame(s1_a, s2_a);

            var i1_a = scope1.ServiceProvider.GetRequiredService<IJornadaIntegracao>();
            var i1_b = scope1.ServiceProvider.GetRequiredService<IJornadaIntegracao>();
            var i2_a = scope2.ServiceProvider.GetRequiredService<IJornadaIntegracao>();

            Assert.Same(i1_a, i1_b);
            Assert.NotSame(i1_a, i2_a);

            var c1_a = scope1.ServiceProvider.GetRequiredService<IConfiguracaoAmbiente>();
            var c1_b = scope1.ServiceProvider.GetRequiredService<IConfiguracaoAmbiente>();
            var c2_a = scope2.ServiceProvider.GetRequiredService<IConfiguracaoAmbiente>();

            Assert.Same(c1_a, c1_b);
            Assert.NotSame(c1_a, c2_a);
        }

        [Fact]
        public void HttpClientFactory_DeveCriarCliente()
        {
            var (sp, _) = BuildProviderFromStartup();
            var factory = sp.GetRequiredService<IHttpClientFactory>();
            var client = factory.CreateClient("qualquer");
            Assert.NotNull(client);
        }

        [Fact]
        public void Configure_DeveDefinirCulturePadrao_ptBR()
        {
            var originalDefault = CultureInfo.DefaultThreadCurrentCulture;

            try
            {
                var (sp, sc) = BuildProviderFromStartup();
                Assert.Equal("pt-BR", CultureInfo.DefaultThreadCurrentCulture?.Name);
            }
            finally
            {
                CultureInfo.DefaultThreadCurrentCulture = originalDefault;
            }
        }

        [Fact]
        public void NovaThread_DeveHerdarCulture_ptBR()
        {
            var originalDefault = CultureInfo.DefaultThreadCurrentCulture;

            try
            {
                var (sp, sc) = BuildProviderFromStartup();

                string? name = null;
                var t = new Thread(() => name = CultureInfo.CurrentCulture.Name);
                t.Start();
                t.Join();

                Assert.Equal("pt-BR", name);
            }
            finally
            {
                CultureInfo.DefaultThreadCurrentCulture = originalDefault;
            }
        }
    }
}
