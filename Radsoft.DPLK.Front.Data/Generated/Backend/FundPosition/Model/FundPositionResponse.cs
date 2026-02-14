using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class FundPositionResponse : IMapResponse<FundPositionResponse, Radsoft.DPLK.Front.Data.Model.FundPosition>
{
	public Guid FundPositionId { get; set; }
	public decimal? Amount { get; set; }
	public decimal? AvgPrice { get; set; }
	public long? CoreEndDayTrailsId { get; set; }
	public long? CoreFundId { get; set; }
	public long CoreFundPositionId { get; set; }
	public long? CoreParticipantId { get; set; }
	public long? CoreProductId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateOnly? Date { get; set; }
	public decimal? EmployerAmount { get; set; }
	public decimal? EmployerMarketValue { get; set; }
	public decimal? EmployerUnit { get; set; }
	public decimal? EmployerUnrealized { get; set; }
	public decimal? MarketValue { get; set; }
	public decimal? Nav { get; set; }
	public string ParticipantType { get; set; }
	public string SourceOfFundType { get; set; }
	public string Status { get; set; }
	public decimal? Unit { get; set; }
	public decimal? Unrealized { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.FundPosition, FundPositionResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

