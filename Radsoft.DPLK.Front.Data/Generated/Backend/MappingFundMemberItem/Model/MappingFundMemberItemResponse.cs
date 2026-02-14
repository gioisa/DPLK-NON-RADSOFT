using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class MappingFundMemberItemResponse : IMapResponse<MappingFundMemberItemResponse, Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem>
{
	public Guid MappingFundMemberItemId { get; set; }
	public long? CoreFundId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid MappingFundMemberId { get; set; }
	public int? Persentase { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem, MappingFundMemberItemResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

