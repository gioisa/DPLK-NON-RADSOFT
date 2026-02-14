using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class MappingFundMemberRequest
{
	public long? CoreGroupParticipantMemberId { get; set; }
	public DateOnly? EffectiveDate { get; set; }
	[Required]
	public Guid MappingFundId { get; set; }
	public string Status { get; set; }

}

