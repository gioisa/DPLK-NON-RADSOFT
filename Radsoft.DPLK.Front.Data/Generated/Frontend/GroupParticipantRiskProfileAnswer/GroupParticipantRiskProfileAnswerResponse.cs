using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantRiskProfileAnswerResponse
{
	public Guid GroupParticipantRiskProfileAnswerId { get; set; }
	public long? CoreGroupParticipantRiskProfileAnswerId { get; set; }
	public long? CoreGroupParticipantRiskProfileId { get; set; }
	public long? CoreRiskProfileAnswerId { get; set; }
	public long? CoreRiskProfileQuestionId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid GroupParticipantRiskProfileId { get; set; }
	public string RiskProfileAnwserText { get; set; }
	public string RiskProfileQuestionText { get; set; }
	public int? Score { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

