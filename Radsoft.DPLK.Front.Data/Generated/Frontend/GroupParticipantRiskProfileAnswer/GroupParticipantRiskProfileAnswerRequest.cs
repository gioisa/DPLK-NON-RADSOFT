using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantRiskProfileAnswerRequest
{
	public long? CoreGroupParticipantRiskProfileAnswerId { get; set; }
	public long? CoreGroupParticipantRiskProfileId { get; set; }
	public long? CoreRiskProfileAnswerId { get; set; }
	public long? CoreRiskProfileQuestionId { get; set; }
	[Required]
	public Guid GroupParticipantRiskProfileId { get; set; }
	public string RiskProfileAnwserText { get; set; }
	public string RiskProfileQuestionText { get; set; }
	public int? Score { get; set; }

}

