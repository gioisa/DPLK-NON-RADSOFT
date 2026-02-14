namespace Radsoft.DPLK.Front.Core.Model;

public class GetParticipantInformasiPribadiRequest : IRequest<ObjectResponse<ParticipantInformasiPribadiResponse>>
{
    public Guid ParticipantId { get; set; }
}
