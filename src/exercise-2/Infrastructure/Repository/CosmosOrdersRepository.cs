using exercise_2.contracts;
using exercise_2.Domain;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;

namespace exercise_2.Infrastructure.Repository
{
    public sealed class CosmosOrdersRepository(ICosmosContainerProvider provider) : IOrdersRepository
    {
        private Container C => provider.Container;

        public async Task<Order> CreateAsync(Order order, CancellationToken ct = default)
        {
            var resp = await C.CreateItemAsync(order, new PartitionKey(order.CustomerId), cancellationToken: ct);
            return resp.Resource;
        }

        public async Task<IReadOnlyList<Order>> GetByCustomerIdAsync(string customerId, CancellationToken ct = default)
        {
            var feed = C.GetItemLinqQueryable<Order>(requestOptions: new QueryRequestOptions
            {
                PartitionKey = new PartitionKey(customerId)
            })
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.CreatedAt)
                .ToFeedIterator();

            var results = new List<Order>();
            while (feed.HasMoreResults)
            {
                var order = await feed.ReadNextAsync();
                results.AddRange(order);
            }

            return results;
        }

        public async Task<Order?> UpdateStatusAsync(UpdateOrderStatusDto partialOrder, CancellationToken ct = default)
        {
            try
            {
                var order = await C.PatchItemAsync<Order>(id: partialOrder.Id, partitionKey: new PartitionKey(partialOrder.CustomerId), patchOperations: [
                    PatchOperation.Replace("/status", partialOrder.Status)
                ], cancellationToken: ct);

                return order.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public async Task DeleteAsync(string id, string customerId, CancellationToken ct = default)
        {
            try
            {
                await C.DeleteItemAsync<Order>(id, new PartitionKey(customerId), cancellationToken: ct);
            }
            catch (Exception) { }

            return;
        }
    }
}
