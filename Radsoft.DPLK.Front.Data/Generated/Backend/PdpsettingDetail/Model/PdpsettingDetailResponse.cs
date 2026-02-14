using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class PdpsettingDetailResponse : IMapResponse<PdpsettingDetailResponse, Radsoft.DPLK.Front.Data.Model.PdpsettingDetail>
{
	public Guid PdpsettingDetailId { get; set; }
	public long? CorePdpsettingDetailId { get; set; }
	public long? CorePdpsettingId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string FieldName { get; set; }
	public Guid PdpsettingId { get; set; }
	public string Type { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string Value { get; set; }
	public string ValueType { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.PdpsettingDetail, PdpsettingDetailResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

