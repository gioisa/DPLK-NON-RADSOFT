using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class RiskProfileAnswerResponse
{
	public long RiskProfileAnswerId { get; set; }
	public string Answer { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Description { get; set; }
	public int? Ordinal { get; set; }
	public long RiskProfileQuestionId { get; set; }
	public int Score { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

