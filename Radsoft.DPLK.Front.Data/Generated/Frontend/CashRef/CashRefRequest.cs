using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class CashRefRequest
{
	public string BankAccountName { get; set; }
	public string BankAccountNumber { get; set; }
	public long? CoreBankBranchId { get; set; }
	public long? CoreBankId { get; set; }
	[Required]
	public long CoreCashRefId { get; set; }
	public string MvCurrency { get; set; }
	[Required]
	public string Name { get; set; }
	public string Status { get; set; }

}

