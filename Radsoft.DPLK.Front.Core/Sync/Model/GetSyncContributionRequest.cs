namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncContributionIndividuRequest : IRequest<ListResponse<GetSyncContributionIndividuResponse>>
{
    public long ParticipantId { get; set; }
}

public class GetSyncContributionGroupPicRequest : IRequest<ListResponse<GetSyncContributionGroupResponse>>
{
    public long GroupParticipantId { get; set; }
}

public class GetSyncContributionGroupMemberRequest : IRequest<ListResponse<GetSyncContributionGroupResponse>>
{
    public long GroupParticipantMemberId { get; set; }
}
