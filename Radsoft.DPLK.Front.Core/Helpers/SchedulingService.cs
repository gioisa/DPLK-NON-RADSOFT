using Hangfire;

namespace Radsoft.DPLK.Front.Core.Helpers;

public interface ISchedulingService
{
    Task SyncFund();
}

public class SchedulingService : ISchedulingService
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;

    public SchedulingService(
        ILogger<SchedulingService> logger,
        IMediator mediator)
    {
        _Logger = logger;
        _Mediator = mediator;
    }

    [AutomaticRetry(Attempts = 3, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
    [DisableConcurrentExecution(timeoutInSeconds: 60 * 30)]
    public async Task SyncFund()
    {
        _Logger.LogInformation("Update Fund from Core Started at {timeoffset} | {time}", DateTimeOffset.Now, DateTime.Now);
        await _Mediator.Send(new UpdateFromCoreFundRequest());
        _Logger.LogInformation("Update Fund from Core Ended at {timeoffset} | {time}", DateTimeOffset.Now, DateTime.Now);
    }
}
