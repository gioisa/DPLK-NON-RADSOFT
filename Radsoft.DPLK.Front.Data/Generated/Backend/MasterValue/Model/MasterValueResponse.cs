using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class MasterValueResponse : IMapResponse<MasterValueResponse, Radsoft.DPLK.Front.Data.Model.MasterValue>
{
	public Guid MasterValueId { get; set; }
	public string Code { get; set; }
	public long CoreMasterValueId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Description { get; set; }
	public bool? IsDeleted { get; set; }
	public int? Ordinal { get; set; }
	public long? ParentId { get; set; }
	public string Type { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string V1 { get; set; }
	public string V2 { get; set; }
	public string V3 { get; set; }
	public string V4 { get; set; }
	public string V5 { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.MasterValue, MasterValueResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

