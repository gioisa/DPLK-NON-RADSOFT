using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class TaxSettingResponse
{
	public Guid TaxSettingId { get; set; }
	public long? CoreTaxSettingId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateOnly? EffectiveDate { get; set; }
	public bool? IsContributionReturnFreeofTax { get; set; }
	public bool? IsDeathRetirementBenefitsFreeofTax { get; set; }
	public decimal? PphFinalRate { get; set; }
	public decimal? Ptkpfinal { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

