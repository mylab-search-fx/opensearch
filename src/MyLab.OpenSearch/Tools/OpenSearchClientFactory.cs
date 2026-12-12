using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MyLab.Log.Fluent;
using MyLab.OpenSearch.Options;
using MyLab.OpenSearch.Serialzation;
using OpenSearch.Client;
using OpenSearch.Net;

namespace MyLab.OpenSearch.Tools;

class OpenSearchClientFactory
{
    public static IOpenSearchClient Create(IServiceProvider serviceProvider)
    {
        var opts = serviceProvider.GetRequiredService<IOptions<OpenSearchOptions>>();
        var log = serviceProvider.GetService<IFluentLogger<OpenSearchClientFactory>>();
        var requestLog = serviceProvider.GetService<IFluentLogger<RequestLog>>();

        try
        {
            var connectionPool = ConnectionPoolFactory.Create(opts.Value);
            var settings = CreateSettings(opts.Value, connectionPool, requestLog);
            return new OpenSearchClient(settings);
        }
        catch (Exception e)
        {
            log?.Error(e).Write();
            throw;
        }
    }

    public static ConnectionSettings CreateSettings(OpenSearchOptions opts, IConnectionPool pool, IFluentLogger? requestLog)
    {
        var s = opts.JsonSerializerOptions != null
            ? new ConnectionSettings(pool, (_, _) => new MyLabOpenSearchSerializer(opts.JsonSerializerOptions))
            : new ConnectionSettings(pool).UseSystemTextJson();

        if (opts.BasicAuth != null)
        {
            s = opts.BasicAuth.IsValid() ?
                s.BasicAuthentication(opts.BasicAuth.User, opts.BasicAuth.Password) 
                : throw new InvalidOperationException($"{nameof(opts.BasicAuth)} is invalid");
        }

        if (opts.IgnoreServerSslCertificate)
        {
            s = s.ServerCertificateValidationCallback((_, _, _, _) => true);
        }

        if (opts.Debug)
        {
            if (requestLog != null)
            {
                s = s.EnableDebugMode(cd =>
                {
                    requestLog.Debug("OpenSearch request has been completed")
                        .AndFactIs("success", cd.Success)
                        .AndFactIs("dump", cd.DebugInformation)
                        .Write();
                });
            }
            else
            {
                s = s.EnableDebugMode();
            }
        }

        return s;
    }

    sealed class RequestLog;
}