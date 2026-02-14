using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ConfigRequest
{
	[Required]
	public string Category { get; set; }
	[Required]
	public string Name { get; set; }
	[Required]
	public string Value { get; set; }

}

