using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class FundRequest
{
	[Required]
	public long CoreFundId { get; set; }
	public string Description { get; set; }
	public DateOnly? DueDate { get; set; }
	public string FundCode { get; set; }
	public string MvCurrency { get; set; }
	public string MvFundType { get; set; }
	public string MvRiskAppetite { get; set; }
	public string Name { get; set; }
	public string Status { get; set; }

}

