using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class TaxSettingRequest
{
	public long? CoreTaxSettingId { get; set; }
	public DateOnly? EffectiveDate { get; set; }
	public bool? IsContributionReturnFreeofTax { get; set; }
	public bool? IsDeathRetirementBenefitsFreeofTax { get; set; }
	public decimal? PphFinalRate { get; set; }
	public decimal? Ptkpfinal { get; set; }
	public string Status { get; set; }

}

