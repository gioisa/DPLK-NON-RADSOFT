using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class SubmitGroupContributionPaymentCodeOuterRequest
{
    public List<Guid> Ids { get; set; } = [];
}

public class SubmitGroupContributionPaymentCodeRequest : SubmitGroupContributionPaymentCodeOuterRequest, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
}
#endregion

internal class SubmitGroupContributionPaymentCodeHandler : IRequestHandler<SubmitGroupContributionPaymentCodeRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public SubmitGroupContributionPaymentCodeHandler(
        ILogger<SubmitGroupContributionPaymentCodeHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(SubmitGroupContributionPaymentCodeRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = await _Context.Entity<Data.Model.GroupContributionPaymentCode>()
                .Where(a => request.Ids.Contains(a.GroupContributionPaymentCodeId))
                .ToListAsync();

            data.ForEach(a =>
            {
                a.Status = StatusApproval.Active.ToString();
                a.UpdatedBy = request.UserAccountId.ToString();
                a.UpdatedAt = DateTime.Now;
            });

            _Context.Update(data);

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at Submit", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Submit Payment Code");
            result.Error("Failed Submit Payment Code", ex.Message);
        }
        return result;
    }
}
