using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class MappingFundItemRequest
{
	public long? CoreFundId { get; set; }
	[Required]
	public Guid MappingFundId { get; set; }
	public int? Persentase { get; set; }

}

