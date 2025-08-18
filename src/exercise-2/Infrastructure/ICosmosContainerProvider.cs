using Microsoft.Azure.Cosmos;

namespace exercise_2.Infrastructure
{

    public interface ICosmosContainerProvider
    {
        Container Container { get; }
    }

}
