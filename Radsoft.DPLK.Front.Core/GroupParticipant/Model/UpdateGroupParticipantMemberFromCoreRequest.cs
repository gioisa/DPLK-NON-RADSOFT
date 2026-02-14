namespace Radsoft.DPLK.Front.Core.Model;

public class UpdateGroupParticipantMemberFromCoreRequest : IRequest<StatusResponse>
{
    public long CoreGroupParticipantMemberId { get; set; }
    public Guid UserAccountId { get; set; }
}
