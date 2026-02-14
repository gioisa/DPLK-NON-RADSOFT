using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantChangeRequestRequest
{
	[Required]
	public long CoreParticipantId { get; set; }
	[Required]
	public byte[] DataChange { get; set; }
	public string NotesApproval { get; set; }
	[Required]
	public Guid ParticipantId { get; set; }
	[Required]
	public string ParticipantType { get; set; }
	[Required]
	public string Status { get; set; }

}

