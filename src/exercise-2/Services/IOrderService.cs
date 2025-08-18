using exercise_2.contracts;
using exercise_2.Domain;
using OneOf;

public record NotFound;

namespace exercise_2.Services
{
    public interface IOrderService
    {
        Task<Order> CreateAsync(CreateOrderDto dto, CancellationToken ct = default);
        Task<IReadOnlyList<Order>> GetByCustomerIdAsync(string customerId, CancellationToken ct = default);
        Task<OneOf<Order, NotFound>> UpdateStatusAsync(UpdateOrderStatusDto dto, CancellationToken ct = default);
        Task DeleteAsync(string id, string customerId, CancellationToken ct = default);
    }
}
