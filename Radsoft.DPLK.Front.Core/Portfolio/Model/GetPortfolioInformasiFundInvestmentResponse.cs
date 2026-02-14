namespace Radsoft.DPLK.Front.Core.Model;

public class GetPortfolioInformasiFundInvestmentResponse
{
    public DateOnly Date { get; set; }
    public string Fund { get; set; }
    public MasterValueReferenceModel FundType { get; set; }
    public MasterValueReferenceModel Currency { get; set; }
    public MasterValueReferenceModel RiskAppetie { get; set; }
    public decimal MarketValue { get; set; }
    public decimal EmployerMarketValue { get; set; }
    public decimal TotalMarketValue { get; set; }
    public decimal Amount { get; set; }
    public decimal EmployerAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Unit { get; set; }
    public decimal EmployerUnit { get; set; }
    public decimal TotalUnit { get; set; }
    public decimal Unrealized { get; set; }
    public decimal EmployerUnrealized { get; set; }
    public decimal TotalUnrealized { get; set; }
}

