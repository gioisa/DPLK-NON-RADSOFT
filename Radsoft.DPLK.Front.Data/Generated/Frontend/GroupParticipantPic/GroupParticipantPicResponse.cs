using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantPicResponse
{
	public Guid GroupParticipantPicId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantPicId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Email { get; set; }
	public Guid GroupParticipantId { get; set; }
	public bool? IsDeleted { get; set; }
	public string Name { get; set; }
	public string Nip { get; set; }
	public string Phone { get; set; }
	public string Title { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

