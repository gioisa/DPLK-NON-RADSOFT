namespace Radsoft.DPLK.Front.Core.Model;

public class SubmitParticipantRequest : IRequest<StatusResponse>
{
    public Guid UserAccountId { get; set; }
}
