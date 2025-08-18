using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace exercise_2.contracts
{
    public record CreateOrderDto
    {
        [JsonProperty("customerId"), Required(ErrorMessage = "Customer ID is required.")]
        [StringLength(36, ErrorMessage = "Customer ID must be 36 characters long.")]
        public string CustomerId { get; init; } = default!;

        [JsonProperty("productName"), Required(ErrorMessage = "Product name is required.")]
        [StringLength(200, ErrorMessage = "Product name must be up to 200 characters long.")]
        public string ProductName { get; init; } = default!;

        [JsonProperty("amount"), Range(0f, double.MaxValue, ErrorMessage = "Amount must be a positive number.")]
        public decimal Amount { get; init; } = 0m;
    }
}
