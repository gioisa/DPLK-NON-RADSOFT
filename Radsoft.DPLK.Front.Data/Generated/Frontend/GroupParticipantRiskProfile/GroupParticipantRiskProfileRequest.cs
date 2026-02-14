using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantRiskProfileRequest
{
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantRiskProfileId { get; set; }
	[Required]
	public DateOnly Date { get; set; }
	[Required]
	public Guid GroupParticipantId { get; set; }
	public string ProfileName { get; set; }
	public int? TotalScore { get; set; }

}

