using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class MappingFundMemberRequest
{
	public long? CoreGroupParticipantMemberId { get; set; }
	public DateOnly? EffectiveDate { get; set; }
	[Required]
	public Guid MappingFundId { get; set; }
	public string Status { get; set; }

}

