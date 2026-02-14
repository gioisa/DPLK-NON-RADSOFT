using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class PtkpstatusSettingRequest
{
	public long? CorePtkpstatusSettingId { get; set; }
	public long? CoreTaxSettingId { get; set; }
	public string Description { get; set; }
	public bool? IsDeleted { get; set; }
	public decimal? Nominal { get; set; }
	public string StatusType { get; set; }

}

