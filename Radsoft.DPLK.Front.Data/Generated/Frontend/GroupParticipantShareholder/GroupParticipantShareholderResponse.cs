using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantShareholderResponse
{
	public Guid GroupParticipantShareholderId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantShareholderId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid GroupParticipantId { get; set; }
	public bool? IsDeleted { get; set; }
	public string Name { get; set; }
	public int? SharesPct { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

