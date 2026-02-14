namespace Radsoft.DPLK.Front.Core.Model;

public class GetGroupParticipantMiniInfoRequest : IRequest<ObjectResponse<GroupParticipantMiniInfoResponse>>
{
    public long GroupParticipantId { get; set; }
}
