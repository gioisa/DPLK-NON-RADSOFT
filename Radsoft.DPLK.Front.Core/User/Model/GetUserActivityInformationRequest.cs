namespace Radsoft.DPLK.Front.Core.Model;

public class GetUserActivityInformationRequest : IRequest<ObjectResponse<GetUserActivityInformationResponse>>
{
    public ParticipantType ParticipantType { get; set; }
    public long CoreParticipantId { get; set; }
    public bool IsPic { get; set; }
}
