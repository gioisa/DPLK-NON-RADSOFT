using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ProductRequest
{
	[Required]
	public string Code { get; set; }
	[Required]
	public string ContributionType { get; set; }
	[Required]
	public long CoreProductId { get; set; }
	[Required]
	public string Name { get; set; }
	[Required]
	public string ParticipantType { get; set; }

}

