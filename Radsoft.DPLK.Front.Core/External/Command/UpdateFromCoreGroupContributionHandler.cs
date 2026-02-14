
namespace Radsoft.DPLK.Front.Core.Command;

internal class UpdateFromCoreGroupContributionHandler : IRequestHandler<UpdateFromCoreGroupContributionRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UpdateFromCoreGroupContributionHandler(
        ILogger<UpdateFromCoreGroupContributionHandler> logger,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UpdateFromCoreGroupContributionRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = await _Context.Entity<Data.Model.GroupContribution>()
                .Where(a => a.GroupContributionId == request.GroupContributionId)
                .Include(a => a.GroupContributionMember)
                .FirstOrDefaultAsync();

            data.UpdatedAt = DateTime.Now;
            data.UpdatedBy = "DPLK Core System";
            data.Status = StatusApproval.Paid.ToString();
            data.CoreGroupContributionGeneratedId = request.CoreGroupContributionGeneratedId;
            
            foreach (var item in data.GroupContributionMember)
            {
                var member = request.Members.Where(a => a.GroupContributionMemberId == item.GroupContributionMemberId).FirstOrDefault();

                item.CoreGroupContributionMemberGeneratedId = member.CoreGroupContributionMemberGeneratedId;
            }

            _Context.Update(data);

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                result.OK();
            }
            else
            {
                _Logger.LogError(commit.ex, "Something went wrong while commit at Update Group Contribution from Core");
                result.Error("Something went wrong while commit at Update Group Contribution from Core", commit.Message);
            }
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Update Group Contribution from Core");
            result.Error("Failed Update Group Contribution from Core", ex.Message);
        }
        return result;
    }
}
