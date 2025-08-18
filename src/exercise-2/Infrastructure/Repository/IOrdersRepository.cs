using exercise_2.contracts;
using exercise_2.Domain;

namespace exercise_2.Infrastructure.Repository
{
    public interface IOrdersRepository
    {
        Task<Order> CreateAsync(Order order, CancellationToken ct = default);
        Task<IReadOnlyList<Order>> GetByCustomerIdAsync(string customerId, CancellationToken ct = default);
        Task<Order?> UpdateStatusAsync(UpdateOrderStatusDto partialOrder, CancellationToken ct = default);
        Task DeleteAsync(string id, string customerId, CancellationToken ct = default);
    }
}
