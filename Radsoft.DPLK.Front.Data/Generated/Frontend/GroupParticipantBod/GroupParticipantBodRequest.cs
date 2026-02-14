using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantBodRequest
{
	public long? CoreGroupParticipantBodId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	[Required]
	public Guid GroupParticipantId { get; set; }
	public bool? IsDeleted { get; set; }
	public string MvCitizenship { get; set; }
	[Required]
	public string Name { get; set; }
	public string Title { get; set; }

}

