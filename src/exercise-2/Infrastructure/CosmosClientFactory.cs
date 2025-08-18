using Microsoft.Azure.Cosmos;

namespace exercise_2.Infrastructure
{
    internal class CosmosClientFactory
    {
        public static CosmosClient GetCosmosClient(CosmosOptions options, bool isDevelopment = false)
        {
            var clientOptions = new CosmosClientOptions
            {
                SerializerOptions = new CosmosSerializationOptions
                {
                    PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase,
                },
                ApplicationName = "OrdersApi",
            };

            // For development, we relax cert requirements
            if (isDevelopment)
            {
                clientOptions.ConnectionMode = ConnectionMode.Gateway;
                clientOptions.LimitToEndpoint = true;
                clientOptions.HttpClientFactory = () =>
                    new HttpClient(new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                    });
            }

            return new CosmosClient(options.ConnectionString, clientOptions);
        }
    }
}
