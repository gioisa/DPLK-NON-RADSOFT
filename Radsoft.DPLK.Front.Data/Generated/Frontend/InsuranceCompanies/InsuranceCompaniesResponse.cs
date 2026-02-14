using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class InsuranceCompaniesResponse
{
	public Guid InsuranceCompanyId { get; set; }
	public string AccountHolderName { get; set; }
	public string AccountNumber { get; set; }
	public string Address { get; set; }
	public string BankBranch { get; set; }
	public string BusinessLicenseNumber { get; set; }
	public string CompanyName { get; set; }
	public long? CoreBankId { get; set; }
	public long CoreInsuranceCompanyId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string PhoneNumber { get; set; }
	public string Status { get; set; }
	public string TaxNumber { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

