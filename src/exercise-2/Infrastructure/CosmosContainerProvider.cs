using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;

namespace exercise_2.Infrastructure
{
    public sealed class CosmosContainerProvider(CosmosClient client, IOptions<CosmosOptions> opt)
        : ICosmosContainerProvider
    {
        private readonly CosmosOptions _o = opt.Value;
        public Container Container => client.GetContainer(_o.Database, _o.Container); // sync accessor
    }
}
