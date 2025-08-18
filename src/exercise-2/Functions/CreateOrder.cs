using exercise_2.contracts;
using exercise_2.Services;
using exercise_2.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;

namespace exercise_2.Functions;

public sealed class CreateOrderFunction(IOrderService service)
{
    [Function("CreateOrder")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "orders")] HttpRequestData req)
    {
        CreateOrderDto? incomingMessage;
        try
        {
            incomingMessage = await req.ReadFromJsonAsync<CreateOrderDto>();
        }
        catch (Exception e)
        {
            // Log the exception if needed
            // For example, you can use a logging framework or write to console
            Console.WriteLine($"Error reading JSON: {e.Message}");

            var badRequest = req.CreateResponse(HttpStatusCode.BadRequest);
            await badRequest.WriteAsJsonAsync(new { Error = "Must contain valid JSON" });
            return badRequest;
        }

        if (incomingMessage == null)
        {
            var badRequest = req.CreateResponse(HttpStatusCode.BadRequest);
            await badRequest.WriteAsJsonAsync(new { Error = "Must contain valid payload" });
            return badRequest;
        }

        if (!SimpleValidator.TryValidate(incomingMessage, out var errors))
        {
            var validationFailed = req.CreateResponse(HttpStatusCode.BadRequest);
            await validationFailed.WriteAsJsonAsync(new { Error = errors });
            return validationFailed;
        }

        var created = await service.CreateAsync(incomingMessage, req.FunctionContext.CancellationToken);
        var res = req.CreateResponse(HttpStatusCode.Created);
        await res.WriteAsJsonAsync(created);
        return res;
    }
}