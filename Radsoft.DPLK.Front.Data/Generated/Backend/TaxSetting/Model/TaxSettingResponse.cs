using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class TaxSettingResponse : IMapResponse<TaxSettingResponse, Radsoft.DPLK.Front.Data.Model.TaxSetting>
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


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.TaxSetting, TaxSettingResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

