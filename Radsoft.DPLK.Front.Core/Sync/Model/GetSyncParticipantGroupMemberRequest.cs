namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncParticipantGroupMemberRequest : IRequest<ObjectResponse<GetSyncParticipantGroupMemberResponse>>
{
    public long GroupParticipantMemberId { get; set; }
}
