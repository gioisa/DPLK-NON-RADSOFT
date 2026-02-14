using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantMemberRiskProfileRequest
{
	public long? CoreGroupParticipantMemberId { get; set; }
	public long? CoreGroupParticipantMemberRiskProfileId { get; set; }
	[Required]
	public DateOnly Date { get; set; }
	[Required]
	public Guid GroupParticipantMemberId { get; set; }
	public string ProfileName { get; set; }
	public int? TotalScore { get; set; }

}

