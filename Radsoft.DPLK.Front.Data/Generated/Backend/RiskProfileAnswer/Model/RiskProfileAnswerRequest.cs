using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class RiskProfileAnswerRequest
{
	[Required]
	public string Answer { get; set; }
	public string Description { get; set; }
	public int? Ordinal { get; set; }
	[Required]
	public long RiskProfileQuestionId { get; set; }
	[Required]
	public int Score { get; set; }

}

