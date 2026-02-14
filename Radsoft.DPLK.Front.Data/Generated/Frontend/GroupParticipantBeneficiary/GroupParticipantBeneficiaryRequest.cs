using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantBeneficiaryRequest
{
	public long? CoreGroupParticipantBeneficiaryId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	[Required]
	public Guid GroupParticipantId { get; set; }
	public bool? IsDeleted { get; set; }
	[Required]
	public string Name { get; set; }
	public int? SharesPct { get; set; }

}

