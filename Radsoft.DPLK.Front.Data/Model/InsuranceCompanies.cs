using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class InsuranceCompanies : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid InsuranceCompanyId { get; set; }
    public long CoreInsuranceCompanyId { get; set; }
    public string CompanyName { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public string TaxNumber { get; set; }
    public string BusinessLicenseNumber { get; set; }
    public long? CoreBankId { get; set; }
    public string AccountNumber { get; set; }
    public string BankBranch { get; set; }
    public string AccountHolderName { get; set; }
    public string Status { get; set; }
}
