using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class RiskProfileQuestionRequest
{
	public int? Ordinal { get; set; }
	[Required]
	public string Question { get; set; }

}

