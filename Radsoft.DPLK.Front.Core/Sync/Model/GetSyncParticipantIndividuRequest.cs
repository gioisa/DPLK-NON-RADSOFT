namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncParticipantIndividuRequest : IRequest<ObjectResponse<GetSyncParticipantIndividuResponse>>
{
    public long ParticipantId { get; set; }
}
