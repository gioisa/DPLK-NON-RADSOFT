using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantMemberBeneficiaryRequest
{
	public long? CoreGroupParticipantMemberBeneficiaryId { get; set; }
	public long? CoreGroupParticipantMemberId { get; set; }
	public DateTime? DateOfBirth { get; set; }
	[Required]
	public Guid GroupParticipantMemberId { get; set; }
	public string IdNumber { get; set; }
	public bool? IsDeleted { get; set; }
	public string MvBeneficiaryRelation { get; set; }
	public string Name { get; set; }
	public string PlaceOfBirth { get; set; }

}

