using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class FundResponse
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

}

