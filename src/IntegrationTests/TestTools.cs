using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyLab.Log;
using MyLab.Log.XUnit;
using MyLab.OpenSearch.Options;
using Xunit.Abstractions;

namespace IntegrationTests
{
    static class TestTools
    {
        public static readonly OpenSearchBasicAuthentication AdminBasicAuth = new()
        {
            User = "admin",
            Password = ",w^&i!.m6A"
        };

        public static readonly OpenSearchBasicAuthentication MonitorBasicAuth = new()
        {
            User = "monitor",
            Password = ",w^&i!.m6A"
        };

        public static readonly OpenSearchBasicAuthentication NoRightsBasicAuth = new()
        {
            User = "no-rights",
            Password = ",w^&i!.m6A"
        };

        public static Action<OpenSearchOptions> ConfigureConnectedHost => options =>
        {
            options.Host = "https://localhost:19200";
            
        };

        public static Action<OpenSearchOptions> ConfigureDisconnectedHost => options =>
        {
            options.Host = "https://localhost:19201";
        };

        public static Action<OpenSearchOptions> ConfigureMixedHostPool => options =>
        {
            options.HostPool =
            [
                "https://localhost:19200",
                "https://localhost:19201"
            ];
        };

        public static ServiceProvider CreateApp(ITestOutputHelper? output, Action<OpenSearchOptions> configureOpenSearch)
        {
            var services = new ServiceCollection();

            services
                .AddLogging(c =>
                {
                    c.AddFilter(_ => true);
                    c.AddMyLabConsole();
                    if (output != null)
                        c.AddXUnit(output);
                })
                .AddOpenSearch()
                .ConfigureOpenSearch(configureOpenSearch)
                .ConfigureOpenSearch(o =>
                {
                    o.IgnoreServerSslCertificate = true;
                    o.Debug = true;
                });

            services
                .AddHealthChecks()
                .AddOpenSearch();

            return services.BuildServiceProvider();
        }
    }
}
