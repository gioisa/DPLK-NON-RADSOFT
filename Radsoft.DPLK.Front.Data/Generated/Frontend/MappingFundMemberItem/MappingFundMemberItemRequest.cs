using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class MappingFundMemberItemRequest
{
	public long? CoreFundId { get; set; }
	[Required]
	public Guid MappingFundMemberId { get; set; }
	public int? Persentase { get; set; }

}

