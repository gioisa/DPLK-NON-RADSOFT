using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantBeneficiaryRequest
{
	public long? CoreParticipantBeneficiaryId { get; set; }
	public long? CoreParticipantId { get; set; }
	public DateTime? DateOfBirth { get; set; }
	public string IdNumber { get; set; }
	public bool? IsDeleted { get; set; }
	public string MvBeneficiaryRelation { get; set; }
	[Required]
	public string Name { get; set; }
	[Required]
	public Guid ParticipantId { get; set; }
	public string PlaceOfBirth { get; set; }

}

