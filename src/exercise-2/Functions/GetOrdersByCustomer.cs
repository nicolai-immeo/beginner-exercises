using exercise_2.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;

namespace exercise_2.Functions;

public class GetOrdersByCustomer(IOrderService service)
{

    [Function("GetOrdersByCustomer")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "get", Route = "customers/{customerId}/orders")] HttpRequestData req, string customerId)
    {
        var orders = await service.GetByCustomerIdAsync(customerId, req.FunctionContext.CancellationToken);

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(orders);
        return response;
    }
}