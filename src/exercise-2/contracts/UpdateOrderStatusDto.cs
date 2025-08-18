using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace exercise_2.contracts
{
    public record UpdateOrderStatusDto
    {
        public string Id { get; init; } = default!;

        public string CustomerId { get; init; } = default!;

        [JsonProperty("status"), Required(ErrorMessage = "New Status of order is required")]
        [RegularExpression("^(pending|successful|failed)$")]
        public string Status { get; init; } = default!;
    }
}
