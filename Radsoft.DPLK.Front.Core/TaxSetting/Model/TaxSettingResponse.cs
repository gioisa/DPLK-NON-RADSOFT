namespace Radsoft.DPLK.Front.Core.Model;

public partial class TaxSettingResponse : IMapResponse<TaxSettingResponse, Radsoft.DPLK.Front.Data.Model.TaxSetting>
{
	public Guid Id { get; set; }
	public long? CoreTaxSettingId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateOnly? EffectiveDate { get; set; }
	public bool? IsContributionReturnFreeofTax { get; set; }
	public bool? IsDeathRetirementBenefitsFreeofTax { get; set; }
	public decimal? PphFinalRate { get; set; }
	public decimal? Ptkpfinal { get; set; }
	public StatusApproval Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.TaxSetting, TaxSettingResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.TaxSettingId))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)));
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }
}

