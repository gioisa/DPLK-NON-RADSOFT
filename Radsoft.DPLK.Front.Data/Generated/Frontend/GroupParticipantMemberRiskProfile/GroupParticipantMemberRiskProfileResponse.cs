using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantMemberRiskProfileResponse
{
	public Guid GroupParticipantMemberRiskProfileId { get; set; }
	public long? CoreGroupParticipantMemberId { get; set; }
	public long? CoreGroupParticipantMemberRiskProfileId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateOnly Date { get; set; }
	public Guid GroupParticipantMemberId { get; set; }
	public string ProfileName { get; set; }
	public int? TotalScore { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

