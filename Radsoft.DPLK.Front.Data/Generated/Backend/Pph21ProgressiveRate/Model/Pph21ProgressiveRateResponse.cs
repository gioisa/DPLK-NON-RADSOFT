using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class Pph21ProgressiveRateResponse : IMapResponse<Pph21ProgressiveRateResponse, Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate>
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


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate, Pph21ProgressiveRateResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

