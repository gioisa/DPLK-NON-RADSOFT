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
	public Guid Id { get; set; }
	public long? CoreFundId { get; set; }
    public string FundName { get; set; }
    public string FundDescription { get; set; }
    public MasterValueReferenceModel FundType { get; set; }
    public MasterValueReferenceModel FundCurrency { get; set; }
    public MasterValueReferenceModel FundRisk { get; set; }
    public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid MappingFundMemberId { get; set; }
	public int? Persentase { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem, MappingFundMemberItemResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.MappingFundMemberItemId));
    }
}

