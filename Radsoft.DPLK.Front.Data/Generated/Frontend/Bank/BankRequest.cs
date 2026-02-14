using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class BankRequest
{
	[Required]
	public long CoreBankId { get; set; }
	public string Name { get; set; }

}

