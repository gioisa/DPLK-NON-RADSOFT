namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncFundResponse
{
    public long FundId { get; set; }
    public string FundCode { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string MvFundType { get; set; }
    public string MvCurrency { get; set; }
    public string MvRiskAppetite { get; set; }
    public DateOnly DueDate { get; set; }
    public string Status { get; set; }
}
