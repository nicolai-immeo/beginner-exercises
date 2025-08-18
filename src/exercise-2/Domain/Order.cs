namespace exercise_2.Domain
{
    public sealed record Order
    {
        public string Id { get; init; } = Guid.NewGuid().ToString();

        public required string CustomerId { get; init; }

        public required string ProductName { get; set; }

        public decimal Amount { get; set; }

        public string Status { get; set; } = "pending";

        public DateTimeOffset CreatedAt { get; init; } = DateTime.UtcNow;
    }
}
