using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class PtkpstatusSettingResponse : IMapResponse<PtkpstatusSettingResponse, Radsoft.DPLK.Front.Data.Model.PtkpstatusSetting>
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


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.PtkpstatusSetting, PtkpstatusSettingResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

