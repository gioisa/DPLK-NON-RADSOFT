namespace Radsoft.DPLK.Front.Core.Model;

public class GroupParticipantMemberRiskProfileScoringRequest : GroupParticipantMemberRiskProfileRequest
{
    public List<GroupParticipantMemberRiskProfileAnswerRequest> Answers { get; set; }
}
