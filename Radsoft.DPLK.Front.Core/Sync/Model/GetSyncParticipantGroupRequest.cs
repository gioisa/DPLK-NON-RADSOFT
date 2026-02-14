namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncParticipantGroupRequest : IRequest<ObjectResponse<GetSyncParticipantGroupResponse>>
{
    public long GroupParticipantId { get; set; }
}
