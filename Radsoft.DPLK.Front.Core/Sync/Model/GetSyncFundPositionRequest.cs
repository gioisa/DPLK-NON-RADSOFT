namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncFundPositionIndividuRequest : IRequest<ListResponse<GetSyncFundPositionResponse>>
{
    public long ParticipantId { get; set; }
}

public class GetSyncFundPositionGroupPicRequest : IRequest<ListResponse<GetSyncFundPositionResponse>>
{
    public long GroupParticipantId { get; set; }
}

public class GetSyncFundPositionGroupMemberRequest : IRequest<ListResponse<GetSyncFundPositionResponse>>
{
    public long GroupParticipantMemberId { get; set; }
}

