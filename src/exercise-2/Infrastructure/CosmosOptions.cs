namespace exercise_2.Infrastructure
{
    public record CosmosOptions
    {
        public string ConnectionString { get; init; } = default!;
        public string Database { get; init; } = "LearningDB";
        public string Container { get; init; } = "Orders";
    }
}
