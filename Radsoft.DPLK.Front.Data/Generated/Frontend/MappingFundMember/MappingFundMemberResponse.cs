using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class MappingFundMemberResponse
{
	public Guid MappingFundMemberId { get; set; }
	public long? CoreGroupParticipantMemberId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateOnly? EffectiveDate { get; set; }
	public Guid MappingFundId { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

