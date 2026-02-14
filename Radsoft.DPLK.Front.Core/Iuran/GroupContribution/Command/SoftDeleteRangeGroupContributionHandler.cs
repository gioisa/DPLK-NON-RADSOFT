using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class SoftDeleteRangeGroupContributionOuterRequest
{
    public List<Guid> Ids { get; set; } = [];
}

public class SoftDeleteRangeGroupContributionRequest : SoftDeleteRangeGroupContributionOuterRequest, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
}
#endregion

internal class SoftDeleteRangeGroupContributionHandler : IRequestHandler<SoftDeleteRangeGroupContributionRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public SoftDeleteRangeGroupContributionHandler(
        ILogger<SoftDeleteRangeGroupContributionHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(SoftDeleteRangeGroupContributionRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = await _Context.Entity<Data.Model.GroupContribution>()
                .Where(a => request.Ids.Contains(a.GroupContributionId))
                .ToListAsync();

            data.ForEach(a =>
            {
                a.Status = StatusApproval.Rejected.ToString();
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
                result.Error("Error while commit at Delete", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Delete Group Contribution");
            result.Error("Failed Delete Group Contribution", ex.Message);
        }
        return result;
    }
}
