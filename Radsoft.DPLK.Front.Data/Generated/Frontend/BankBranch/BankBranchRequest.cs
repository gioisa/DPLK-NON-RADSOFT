using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class BankBranchRequest
{
	public string AddressLine { get; set; }
	public string Attn1 { get; set; }
	public string Attn2 { get; set; }
	[Required]
	public long CoreBankBranchId { get; set; }
	[Required]
	public long CoreBankId { get; set; }
	public string Email1 { get; set; }
	public string Email2 { get; set; }
	public string Fax1 { get; set; }
	public string Fax2 { get; set; }
	[Required]
	public string Name { get; set; }
	public string Phone1 { get; set; }
	public string Phone2 { get; set; }

}

