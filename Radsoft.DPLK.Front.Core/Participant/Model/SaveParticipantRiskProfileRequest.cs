namespace Radsoft.DPLK.Front.Core.Model;

public class SaveParticipantRiskProfileRequest : ParticipantRiskProfileRequest, IRequest<StatusResponse>
{
    public Guid UserAccountId { get; set; }
}
