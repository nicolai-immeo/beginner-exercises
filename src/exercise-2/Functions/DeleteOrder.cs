using exercise_2.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;

namespace exercise_2.Functions;

public class DeleteOrder(IOrderService service)
{
    [Function("DeleteOrder")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "delete", Route = "customers/{customerId}/orders/{orderId}")] HttpRequestData req, string customerId, string orderId)
    {
        await service.DeleteAsync(orderId, customerId, req.FunctionContext.CancellationToken);
        return req.CreateResponse(HttpStatusCode.OK);
    }
}