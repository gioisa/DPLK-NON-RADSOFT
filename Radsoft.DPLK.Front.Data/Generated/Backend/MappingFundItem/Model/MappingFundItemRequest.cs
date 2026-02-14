using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class MappingFundItemRequest
{
	public long? CoreFundId { get; set; }
	[Required]
	public Guid MappingFundId { get; set; }
	public int? Persentase { get; set; }

}

