namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncParticipantGroupMemberResponse
{
    public SyncGroupParticipantMemberModel Member { get; set; }
    public List<SyncGroupParticipantMemberBeneficiaryModel> Beneficiaries { get; set; }
    public SyncGroupParticipantMemberRiskProfileModel RiskProfile { get; set; }
    public List<SyncGroupParticipantMemberRiskProfileAnswerModel> RiskProfileAnswers { get; set; }
}
