using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace TestCompany.TimerFunction;

public class TimerFunction
{
    private readonly ILogger<TimerFunction> _logger;

    public TimerFunction(ILogger<TimerFunction> logger)
    {
        _logger = logger;
    }

    [Function(nameof(TimerFunction))]
    public static void Run(
        [TimerTrigger("*/10 * * * * *")] TimerInfo timerInfo,
        FunctionContext context
    )
    {
        var logger = context.GetLogger(nameof(TimerFunction));
        logger.LogInformation(
            $"Function Ran. Next timer schedule = {timerInfo.ScheduleStatus?.Next}"
        );
    }
}
