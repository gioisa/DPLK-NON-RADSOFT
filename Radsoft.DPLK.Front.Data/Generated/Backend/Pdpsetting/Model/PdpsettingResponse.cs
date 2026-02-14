using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class PdpsettingResponse : IMapResponse<PdpsettingResponse, Radsoft.DPLK.Front.Data.Model.Pdpsetting>
{
	public Guid PdpsettingId { get; set; }
	public long? CoreOrganizationId { get; set; }
	public long? CorePdpsettingId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateOnly? EffectiveDate { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Pdpsetting, PdpsettingResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

