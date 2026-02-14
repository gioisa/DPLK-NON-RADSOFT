using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class SubmitGroupContributionOuterRequest
{
    public List<Guid> Ids { get; set; } = [];
}

public class SubmitGroupContributionRequest : SubmitGroupContributionOuterRequest, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
}
#endregion

internal class SubmitGroupContributionHandler : IRequestHandler<SubmitGroupContributionRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public SubmitGroupContributionHandler(
        ILogger<SubmitGroupContributionHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(SubmitGroupContributionRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = await _Context.Entity<Data.Model.GroupContribution>()
                .Where(a => request.Ids.Contains(a.GroupContributionId))
                .ToListAsync();

            data.ForEach(a =>
            {
                a.Status = StatusApproval.ProcessApproval.ToString();
                a.UpdatedBy = request.UserAccountId.ToString();
                a.UpdatedAt = DateTime.Now;
            });

            _Context.Update(data);

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();

                foreach (var item in data)
                {
                    _Mediator.Enqueue("Submit Group Contribution to Core", new SubmitToCoreGroupContributionRequest
                    {
                        GroupContributionId = item.GroupContributionId
                    });
                }
            }
            else
                result.Error("Error while commit at Submit", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Submit Group Contribution");
            result.Error("Failed Submit Group Contribution", ex.Message);
        }
        return result;
    }
}
