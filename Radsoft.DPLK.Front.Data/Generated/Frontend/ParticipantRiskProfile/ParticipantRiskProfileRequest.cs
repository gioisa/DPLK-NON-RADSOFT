using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantRiskProfileRequest
{
	public long? CoreParticipantId { get; set; }
	public long? CoreParticipantRiskProfileId { get; set; }
	[Required]
	public DateOnly Date { get; set; }
	[Required]
	public Guid ParticipantId { get; set; }
	public string ProfileName { get; set; }
	public int? TotalScore { get; set; }

}

