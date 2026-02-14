using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class InsuranceCompaniesRequest
{
	[Required]
	public string AccountHolderName { get; set; }
	[Required]
	public string AccountNumber { get; set; }
	[Required]
	public string Address { get; set; }
	[Required]
	public string BankBranch { get; set; }
	[Required]
	public string BusinessLicenseNumber { get; set; }
	[Required]
	public string CompanyName { get; set; }
	public long? CoreBankId { get; set; }
	[Required]
	public long CoreInsuranceCompanyId { get; set; }
	[Required]
	public string PhoneNumber { get; set; }
	public string Status { get; set; }
	[Required]
	public string TaxNumber { get; set; }

}

