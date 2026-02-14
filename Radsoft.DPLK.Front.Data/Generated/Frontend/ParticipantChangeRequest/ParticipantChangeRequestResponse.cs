using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantChangeRequestResponse
{
	public Guid ParticipantChangeRequestId { get; set; }
	public long CoreParticipantId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public byte[] DataChange { get; set; }
	public string NotesApproval { get; set; }
	public Guid ParticipantId { get; set; }
	public string ParticipantType { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

