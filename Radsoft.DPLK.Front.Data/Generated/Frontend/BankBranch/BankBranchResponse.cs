using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class BankBranchResponse
{
	public Guid BankBranchId { get; set; }
	public string AddressLine { get; set; }
	public string Attn1 { get; set; }
	public string Attn2 { get; set; }
	public long CoreBankBranchId { get; set; }
	public long CoreBankId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Email1 { get; set; }
	public string Email2 { get; set; }
	public string Fax1 { get; set; }
	public string Fax2 { get; set; }
	public string Name { get; set; }
	public string Phone1 { get; set; }
	public string Phone2 { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

