using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class Pph21ProgressiveRateResponse
{
	public Guid Pph21ProgressiveRateId { get; set; }
	public long? CorePph21ProgressiveRateId { get; set; }
	public long? CoreTaxSettingId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public decimal? EndValue { get; set; }
	public bool? IsDeleted { get; set; }
	public decimal? StartValue { get; set; }
	public decimal? TaxRatePercent { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

