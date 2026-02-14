using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class MasterValueRequest
{
	[Required]
	public string Code { get; set; }
	[Required]
	public long CoreMasterValueId { get; set; }
	public string Description { get; set; }
	public bool? IsDeleted { get; set; }
	public int? Ordinal { get; set; }
	public long? ParentId { get; set; }
	[Required]
	public string Type { get; set; }
	public string V1 { get; set; }
	public string V2 { get; set; }
	public string V3 { get; set; }
	public string V4 { get; set; }
	public string V5 { get; set; }

}

