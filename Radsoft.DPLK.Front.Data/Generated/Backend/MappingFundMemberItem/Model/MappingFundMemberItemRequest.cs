using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class MappingFundMemberItemRequest
{
	public long? CoreFundId { get; set; }
	[Required]
	public Guid MappingFundMemberId { get; set; }
	public int? Persentase { get; set; }

}

