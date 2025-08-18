using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace exercise_2.Infrastructure
{
    public sealed class CosmosInitializer : IHostedService
    {
        private readonly CosmosClient _client;
        private readonly CosmosOptions _o;
        private readonly ILogger<CosmosInitializer> _log;

        public CosmosInitializer(CosmosClient client, IOptions<CosmosOptions> opt, ILogger<CosmosInitializer> log)
        {
            _client = client;
            _o = opt.Value;
            _log = log;
        }

        public async Task StartAsync(CancellationToken ct)
        {
            var db = await _client.CreateDatabaseIfNotExistsAsync(_o.Database, cancellationToken: ct);
            var props = new ContainerProperties(_o.Container, "/customerId") { };
            _ = await db.Database.CreateContainerIfNotExistsAsync(props, cancellationToken: ct);
        }

        public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
    }
}
