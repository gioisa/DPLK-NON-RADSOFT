using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class MapUserAccountParticipantResponse
{
	public Guid MapUserAccountParticipantId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid? DataParticipantId { get; set; }
	public bool IsPic { get; set; }
	public long? ParticipantId { get; set; }
	public long? ParticipantMemberId { get; set; }
	public string ParticipantType { get; set; }
	public string StatusParticipant { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public Guid UserAccountId { get; set; }

}

