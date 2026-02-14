using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantMemberRiskProfileAnswerRequest
{
	public long? CoreGroupParticipantMemberRiskProfileAnswerId { get; set; }
	public long? CoreGroupParticipantMemberRiskProfileId { get; set; }
	public long? CoreRiskProfileAnswerId { get; set; }
	public long? CoreRiskProfileQuestionId { get; set; }
	[Required]
	public Guid GroupParticipantMemberRiskProfileId { get; set; }
	public string RiskProfileAnwserText { get; set; }
	public string RiskProfileQuestionText { get; set; }
	public int? Score { get; set; }

}

