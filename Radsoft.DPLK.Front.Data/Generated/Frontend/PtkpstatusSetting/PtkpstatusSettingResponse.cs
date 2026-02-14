using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class PtkpstatusSettingResponse
{
	public Guid PtkpstatusSettingId { get; set; }
	public long? CorePtkpstatusSettingId { get; set; }
	public long? CoreTaxSettingId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Description { get; set; }
	public bool? IsDeleted { get; set; }
	public decimal? Nominal { get; set; }
	public string StatusType { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

