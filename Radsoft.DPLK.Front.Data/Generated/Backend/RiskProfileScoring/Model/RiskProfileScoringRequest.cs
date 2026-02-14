using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class RiskProfileScoringRequest
{
	public string Description { get; set; }
	public string ProfileName { get; set; }
	[Required]
	public int ScoreFrom { get; set; }
	[Required]
	public int ScoreTo { get; set; }

}

