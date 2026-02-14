using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantShareholderRequest
{
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantShareholderId { get; set; }
	[Required]
	public Guid GroupParticipantId { get; set; }
	public bool? IsDeleted { get; set; }
	[Required]
	public string Name { get; set; }
	public int? SharesPct { get; set; }

}

