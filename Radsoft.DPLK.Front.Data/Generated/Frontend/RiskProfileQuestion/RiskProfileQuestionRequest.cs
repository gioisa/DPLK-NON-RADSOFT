using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class RiskProfileQuestionRequest
{
	public int? Ordinal { get; set; }
	[Required]
	public string Question { get; set; }

}

