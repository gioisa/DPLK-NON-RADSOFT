using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class BankRequest
{
	[Required]
	public long CoreBankId { get; set; }
	public string Name { get; set; }

}

