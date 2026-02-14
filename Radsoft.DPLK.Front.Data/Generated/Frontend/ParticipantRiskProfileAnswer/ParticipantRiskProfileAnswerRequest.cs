using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantRiskProfileAnswerRequest
{
	public long? CoreParticipantRiskProfileAnswerId { get; set; }
	public long? CoreParticipantRiskProfileId { get; set; }
	public long? CoreRiskProfileAnswerId { get; set; }
	public long? CoreRiskProfileQuestionId { get; set; }
	[Required]
	public Guid ParticipantRiskProfileId { get; set; }
	public string RiskProfileAnwserText { get; set; }
	public string RiskProfileQuestionText { get; set; }
	public int? Score { get; set; }

}

