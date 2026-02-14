using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class MasterValueResponse
{
	public Guid MasterValueId { get; set; }
	public string Code { get; set; }
	public long CoreMasterValueId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Description { get; set; }
	public bool? IsDeleted { get; set; }
	public int? Ordinal { get; set; }
	public long? ParentId { get; set; }
	public string Type { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string V1 { get; set; }
	public string V2 { get; set; }
	public string V3 { get; set; }
	public string V4 { get; set; }
	public string V5 { get; set; }

}

