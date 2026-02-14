using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ConfigRequest
{
	[Required]
	public string Category { get; set; }
	[Required]
	public string Name { get; set; }
	[Required]
	public string Value { get; set; }

}

