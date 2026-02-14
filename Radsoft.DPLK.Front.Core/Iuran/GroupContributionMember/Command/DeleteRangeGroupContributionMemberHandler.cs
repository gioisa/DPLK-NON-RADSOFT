using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class DeleteRangeGroupContributionMemberOuterRequest
{
    public Guid GroupContributionId { get; set; }
    public List<Guid> Ids { get; set; } = [];
}

public class DeleteRangeGroupContributionMemberRequest : DeleteRangeGroupContributionMemberOuterRequest, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
}
#endregion

internal class DeleteRangeGroupContributionMemberHandler : IRequestHandler<DeleteRangeGroupContributionMemberRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public DeleteRangeGroupContributionMemberHandler(
        ILogger<DeleteRangeGroupContributionMemberHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public  async Task<StatusResponse> Handle(DeleteRangeGroupContributionMemberRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            string additionalWhereClause = string.Empty;
            if (request.Ids.Count > 0)
            {
                List<string> ids = [.. request.Ids.Select(a => $"'{a}'")];
                additionalWhereClause = $"AND GroupContributionMemberId IN({(string.Join(", ", ids))})";
            }

            var execute = await _Context.ExecuteQuerySave($"""
                DELETE FROM dbo.GroupContributionMember
                WHERE GroupContributionId = '{request.GroupContributionId}'
                {additionalWhereClause}
                ;
                """);
            if (execute.Success)
            {
                await _Mediator.Send(new UpdateAmountGroupContributionRequest
                {
                    Id = request.GroupContributionId,
                    UserAccountId = request.UserAccountId
                });
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, execute.log));
                result.OK();
            }
            else
                result.Error("Error while commit at Update Amount GroupContributon", $"Message :: {execute.Message}, Detail :: {execute.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Delete Range Group Contribution Member");
            result.Error("Failed Delete Range Group Contribution Member", ex.Message);
        }
        return result;
    }
}
