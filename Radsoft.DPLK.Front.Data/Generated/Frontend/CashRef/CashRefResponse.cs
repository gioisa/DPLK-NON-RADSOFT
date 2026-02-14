using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class CashRefResponse
{
	public Guid CashRefId { get; set; }
	public string BankAccountName { get; set; }
	public string BankAccountNumber { get; set; }
	public long? CoreBankBranchId { get; set; }
	public long? CoreBankId { get; set; }
	public long CoreCashRefId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string MvCurrency { get; set; }
	public string Name { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

