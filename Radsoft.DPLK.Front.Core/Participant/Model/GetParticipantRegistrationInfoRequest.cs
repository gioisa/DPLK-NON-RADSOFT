namespace Radsoft.DPLK.Front.Core.Model;

public class GetParticipantRegistrationInfoRequest : IRequest<ObjectResponse<GetParticipantRegistrationInfoResponse>>
{
    public Guid UserAccountId { get; set; }
}
