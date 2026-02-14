using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class InsuranceCompaniesResponse : IMapResponse<InsuranceCompaniesResponse, Radsoft.DPLK.Front.Data.Model.InsuranceCompanies>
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


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.InsuranceCompanies, InsuranceCompaniesResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

