using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantPicRequest
{
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantPicId { get; set; }
	public string Email { get; set; }
	[Required]
	public Guid GroupParticipantId { get; set; }
	public bool? IsDeleted { get; set; }
	[Required]
	public string Name { get; set; }
	public string Nip { get; set; }
	public string Phone { get; set; }
	public string Title { get; set; }

}

