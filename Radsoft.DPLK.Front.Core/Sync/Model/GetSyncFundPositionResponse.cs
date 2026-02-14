namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncFundPositionResponse
{
    public long FundPositionId { get; set; }
    public long EndDayTrailsId { get; set; }
    public DateOnly Date { get; set; }
    public string ParticipantType { get; set; }
    public long ParticipantId { get; set; }
    public long ProductId { get; set; }
    public long FundId { get; set; }
    public decimal AvgPrice { get; set; }
    public decimal Nav { get; set; }
    public decimal EmployerUnit { get; set; }
    public decimal Unit { get; set; }
    public decimal EmployerAmount { get; set; }
    public decimal Amount { get; set; }
    public decimal EmployerMarketValue { get; set; }
    public decimal MarketValue { get; set; }
    public decimal EmployerUnrealized { get; set; }
    public decimal Unrealized { get; set; }
    public string Status { get; set; }
    public string SourceOfFundType { get; set; }
}
