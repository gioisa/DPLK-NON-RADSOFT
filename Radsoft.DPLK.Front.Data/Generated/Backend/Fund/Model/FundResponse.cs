using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class FundResponse : IMapResponse<FundResponse, Radsoft.DPLK.Front.Data.Model.Fund>
{
	public Guid FundId { get; set; }
	public long CoreFundId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Description { get; set; }
	public DateOnly? DueDate { get; set; }
	public string FundCode { get; set; }
	public string MvCurrency { get; set; }
	public string MvFundType { get; set; }
	public string MvRiskAppetite { get; set; }
	public string Name { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Fund, FundResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

