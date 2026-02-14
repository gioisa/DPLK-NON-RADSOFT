namespace Radsoft.DPLK.Front.Core.Model;

public class UpdateGroupParticipantRequest : IRequest<ObjectResponse<Guid>>
{
    public long CoreGroupParticipantId { get; set; }
    public Guid UserAccountId { get; set; }
}
