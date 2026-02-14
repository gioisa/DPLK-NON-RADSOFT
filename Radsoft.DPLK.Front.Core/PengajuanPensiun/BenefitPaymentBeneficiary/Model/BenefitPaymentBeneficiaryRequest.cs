using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class BenefitPaymentBeneficiaryRequest
{
	public string AddressLine { get; set; }
	public long? AnnuityCompany { get; set; }
	public string BankAccountName { get; set; }
	public string BankAccountNumber { get; set; }
	public string BankBranchName { get; set; }
	public string BankName { get; set; }
	[Required]
	public Guid BenefitPaymentId { get; set; }
	public long? CoreParticipantBeneficiaryId { get; set; }
	public decimal? CurrentFactor { get; set; }
	public string District { get; set; }
	public string Email { get; set; }
	public decimal? EmployerContribution { get; set; }
	public DateTime? EmploymentStartDate { get; set; }
	public string IdCardNumber { get; set; }
	public decimal? InvestmentReturn { get; set; }
	public int? LengthOfServiceYears { get; set; }
	public decimal? LumpSumAmount { get; set; }
	public decimal? LumpSumFactor { get; set; }
	public decimal? LumpSumPensionDeduction { get; set; }
	public decimal? LumpSumPercentage { get; set; }
	public string MobilePhone { get; set; }
	public decimal? MonthlyPensionBenefit { get; set; }
	public string Municipal { get; set; }
	public string BeneficiaryRelationCode { get; set; }
	public string Name { get; set; }
	public decimal? ParticipantContribution { get; set; }
	public ParticipantType ParticipantType { get; set; }
	public string PaymentMethodType { get; set; }
	public int? PaymentPeriodMonths { get; set; }
	public decimal? PensionBenefit { get; set; }
	public decimal? PensionBenefitDeduction { get; set; }
	public decimal? PeriodicAmountPerMonth { get; set; }
	public string PeriodicPaymentType { get; set; }
	public decimal? PeriodicPensionDeduction { get; set; }
	public decimal? PeriodicPercentage { get; set; }
	public decimal? PhDp { get; set; }
	public string Province { get; set; }
	public long? PtkpstatusId { get; set; }
	public string Relation { get; set; }
	public decimal? RewardFactor { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public string Tin { get; set; }
	public decimal? TotalLumpSumPensionBenefit { get; set; }
	public decimal? TotalPensionBenefit { get; set; }
	public decimal? TotalPeriodicPensionBenefit { get; set; }
	public string UrbanVillage { get; set; }
	public decimal? VoluntaryContribution { get; set; }
	public string ZipCode { get; set; }

}

