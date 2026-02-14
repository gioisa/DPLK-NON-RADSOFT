using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class Pph21ProgressiveRateRequest
{
	public long? CorePph21ProgressiveRateId { get; set; }
	public long? CoreTaxSettingId { get; set; }
	public decimal? EndValue { get; set; }
	public bool? IsDeleted { get; set; }
	public decimal? StartValue { get; set; }
	public decimal? TaxRatePercent { get; set; }

}

