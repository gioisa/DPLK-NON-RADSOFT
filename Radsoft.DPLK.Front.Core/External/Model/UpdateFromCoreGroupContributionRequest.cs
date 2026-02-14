namespace Radsoft.DPLK.Front.Core.Model;

public class UpdateFromCoreGroupContributionRequest : IRequest<StatusResponse>
{
    public Guid GroupContributionId { get; set; }
    public long CoreGroupContributionGeneratedId { get; set; }
    public List<UpdateFromCoreGroupContributionMemberRequest> Members { get; set; } = [];
}

public class UpdateFromCoreGroupContributionMemberRequest
{
    public Guid GroupContributionMemberId { get; set; }
    public long CoreGroupContributionMemberGeneratedId { get; set; }
}
