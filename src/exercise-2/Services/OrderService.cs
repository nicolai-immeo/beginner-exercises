using exercise_2.contracts;
using exercise_2.Domain;
using exercise_2.Infrastructure.Repository;
using OneOf;

namespace exercise_2.Services
{
    internal class OrderService(IOrdersRepository repository) : IOrderService
    {

        public async Task<Order> CreateAsync(CreateOrderDto dto, CancellationToken ct = default)
        {
            var newOrder = new Order
            {
                CustomerId = dto.CustomerId,
                ProductName = dto.ProductName,
                Amount = dto.Amount,
            };


            return await repository.CreateAsync(newOrder, ct);
        }

        public async Task<IReadOnlyList<Order>> GetByCustomerIdAsync(string customerId, CancellationToken ct = default)
        {
            return await repository.GetByCustomerIdAsync(customerId, ct);
        }

        public async Task<OneOf<Order, NotFound>> UpdateStatusAsync(UpdateOrderStatusDto dto, CancellationToken ct = default)
        {
            return await repository.UpdateStatusAsync(dto, ct) switch
            {
                Order order => order,
                _ => new NotFound(),
            };
        }

        public async Task DeleteAsync(string id, string customerId, CancellationToken ct = default)
        {
            await repository.DeleteAsync(id, customerId, ct);
            return;
        }
    }
}
