using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class MapUserAccountParticipantRequest
{
	public Guid? DataParticipantId { get; set; }
	[Required]
	public bool IsPic { get; set; }
	public long? ParticipantId { get; set; }
	public long? ParticipantMemberId { get; set; }
	[Required]
	public string ParticipantType { get; set; }
	[Required]
	public string StatusParticipant { get; set; }
	[Required]
	public Guid UserAccountId { get; set; }

}

