using exercise_2.contracts;
using exercise_2.Services;
using exercise_2.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;

namespace exercise_2.Functions;

public class UpdateOrderStatus(IOrderService service)
{

    [Function("UpdateOrderStatus")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "put", Route = "customers/{customerId}/orders/{orderId}")] HttpRequestData req, string customerId, string orderId)
    {
        UpdateOrderStatusDto? order;
        try
        {
            order = await req.ReadFromJsonAsync<UpdateOrderStatusDto>();
        }
        catch (Exception)
        {
            var badRequest = req.CreateResponse(HttpStatusCode.BadRequest);
            await badRequest.WriteAsJsonAsync(new { Error = "Must contain valid JSON" });
            return badRequest;
        }

        if (order == null)
        {
            var badRequest = req.CreateResponse(HttpStatusCode.BadRequest);
            await badRequest.WriteAsJsonAsync(new { Error = "Must contain valid payload" });
            return badRequest;
        }

        if (!SimpleValidator.TryValidate(order, out var errors))
        {
            var badRequest = req.CreateResponse(HttpStatusCode.BadRequest);
            await badRequest.WriteAsJsonAsync(new { Error = errors });
            return badRequest;
        }

        var updateOrderDto = new UpdateOrderStatusDto
        {
            Id = orderId,
            CustomerId = customerId,
            Status = order.Status
        };

        var updatedOrder = await service.UpdateStatusAsync(updateOrderDto, req.FunctionContext.CancellationToken);

        return await updatedOrder.Match(
            async order =>
            {
                var orderResponse = req.CreateResponse(HttpStatusCode.OK);
                await orderResponse.WriteAsJsonAsync(order);
                return orderResponse;
            },
            async notFound =>
            {
                var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                await notFoundResponse.WriteAsJsonAsync(new { Error = "Ressource not found" });
                return notFoundResponse;
            }
        );
    }
}