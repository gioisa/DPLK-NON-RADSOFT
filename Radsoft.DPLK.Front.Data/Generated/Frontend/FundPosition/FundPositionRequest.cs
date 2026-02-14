using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class FundPositionRequest
{
	public decimal? Amount { get; set; }
	public decimal? AvgPrice { get; set; }
	public long? CoreEndDayTrailsId { get; set; }
	public long? CoreFundId { get; set; }
	[Required]
	public long CoreFundPositionId { get; set; }
	public long? CoreParticipantId { get; set; }
	public long? CoreProductId { get; set; }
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

}

