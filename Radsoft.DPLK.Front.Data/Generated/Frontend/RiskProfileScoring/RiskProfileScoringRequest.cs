using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class RiskProfileScoringRequest
{
	public string Description { get; set; }
	public string ProfileName { get; set; }
	[Required]
	public int ScoreFrom { get; set; }
	[Required]
	public int ScoreTo { get; set; }

}

