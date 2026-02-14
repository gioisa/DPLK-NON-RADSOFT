namespace Radsoft.DPLK.Front.Core.Command;

public class UpdateAmountGroupContributionRequest : IRequest<StatusResponse>
{
    public Guid Id { get; set; }
    public Guid UserAccountId { get; set; }
}

internal class UpdateAmountGroupContributionHandler : IRequestHandler<UpdateAmountGroupContributionRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UpdateAmountGroupContributionHandler(
        ILogger<UpdateAmountGroupContributionHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UpdateAmountGroupContributionRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var execute = await _Context.ExecuteQuerySave($"""
                BEGIN
                	DECLARE @V_TotalEmployerGrossAmount DECIMAL(24, 4);
                    DECLARE @V_TotalGrossAmount DECIMAL(24, 4);
                    DECLARE @V_TotalContributionFeeValue DECIMAL(24, 4);
                    DECLARE @V_TotalRegistrationFee DECIMAL(24, 4);
                    DECLARE @V_TotalEmployerNetAmount DECIMAL(24, 4);
                    DECLARE @V_TotalNetAmount DECIMAL(24, 4);

                	SELECT
                        @V_TotalEmployerGrossAmount = SUM(a.EmployerGrossAmount),
                        @V_TotalGrossAmount = SUM(a.GrossAmount),
                        @V_TotalContributionFeeValue = SUM(a.ContributionFeeValue),
                        @V_TotalRegistrationFee = SUM(a.RegistrationFee),
                        @V_TotalEmployerNetAmount = SUM(a.EmployerNetAmount),
                        @V_TotalNetAmount = SUM(a.NetAmount)
                    FROM dbo.GroupContributionMember a
                    WHERE a.GroupContributionId = '{request.Id}';

                    UPDATE a
                    SET a.TotalEmployerGrossAmount = @V_TotalEmployerGrossAmount,
                        a.TotalGrossAmount = @V_TotalGrossAmount,
                        a.TotalContributionFeeValue = @V_TotalContributionFeeValue,
                        a.TotalRegistrationFee = @V_TotalRegistrationFee,
                        a.TotalEmployerNetAmount = @V_TotalEmployerNetAmount,
                        a.TotalNetAmount = @V_TotalNetAmount
                    FROM dbo.GroupContribution a
                    WHERE a.GroupContributionId = '{request.Id}';
                END
                """);

            if (execute.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, execute.log));
                result.OK();
            }
            else
                result.Error("Error while commit at Update Amount GroupContributon", $"Message :: {execute.Message}, Detail :: {execute.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Update Amount GroupContributon");
            result.Error("Failed Update Amount GroupContributon", ex.Message);
        }
        return result;
    }
}
