namespace Radsoft.DPLK.Front.Core.Model;

public class UpdateParticipantRequest : IRequest<ObjectResponse<Guid>>
{
    public long CoreParticipantId { get; set; }
    public Guid UserAccountId { get; set; }
}
