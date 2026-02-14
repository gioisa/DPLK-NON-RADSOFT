using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class BenefitPaymentBeneficiary : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid BenefitPaymentBeneficiaryId { get; set; }
    public Guid BenefitPaymentId { get; set; }
    public string ParticipantType { get; set; }
    public string Name { get; set; }
    public string IdCardNumber { get; set; }
    public string Tin { get; set; }
    public string MobilePhone { get; set; }
    public string Email { get; set; }
    public string Relation { get; set; }
    public string AddressLine { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public string UrbanVillage { get; set; }
    public string District { get; set; }
    public string Municipal { get; set; }
    public string Province { get; set; }
    public string BankAccountName { get; set; }
    public string BankAccountNumber { get; set; }
    public string BankName { get; set; }
    public string BankBranchName { get; set; }
    public string ZipCode { get; set; }
    public string MvBeneficiaryRelation { get; set; }
    public long? PtkpstatusId { get; set; }
    public long? CoreParticipantBeneficiaryId { get; set; }
    public decimal? ParticipantContribution { get; set; }
    public decimal? EmployerContribution { get; set; }
    public decimal? VoluntaryContribution { get; set; }
    public decimal? InvestmentReturn { get; set; }
    public decimal? PensionBenefit { get; set; }
    public decimal? PensionBenefitDeduction { get; set; }
    public decimal? TotalPensionBenefit { get; set; }
    public DateOnly? EmploymentStartDate { get; set; }
    public int? PaymentPeriodMonths { get; set; }
    public int? LengthOfServiceYears { get; set; }
    public decimal? RewardFactor { get; set; }
    public decimal? CurrentFactor { get; set; }
    public decimal? LumpSumFactor { get; set; }
    public decimal? LumpSumPercentage { get; set; }
    public decimal? LumpSumAmount { get; set; }
    public decimal? LumpSumPensionDeduction { get; set; }
    public decimal? TotalLumpSumPensionBenefit { get; set; }
    public decimal? PeriodicPercentage { get; set; }
    public decimal? PeriodicAmountPerMonth { get; set; }
    public decimal? PeriodicPensionDeduction { get; set; }
    public decimal? TotalPeriodicPensionBenefit { get; set; }
    public string PeriodicPaymentType { get; set; }
    public long? AnnuityCompany { get; set; }
    public string PaymentMethodType { get; set; }
    public decimal? MonthlyPensionBenefit { get; set; }
    public decimal? PhDp { get; set; }
}
