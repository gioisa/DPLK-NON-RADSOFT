namespace Radsoft.DPLK.Front.Core.Model;

public partial class BenefitPaymentBeneficiaryResponse : IMapResponse<BenefitPaymentBeneficiaryResponse, Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary>
{
	public Guid Id { get; set; }
	public string AddressLine { get; set; }
	public long? AnnuityCompany { get; set; }
	public string BankAccountName { get; set; }
	public string BankAccountNumber { get; set; }
	public string BankBranchName { get; set; }
	public string BankName { get; set; }
	public Guid BenefitPaymentId { get; set; }
	public long? CoreParticipantBeneficiaryId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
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
	public MasterValueReferenceModel BeneficiaryRelation { get; set; }
	public string Name { get; set; }
	public decimal? ParticipantContribution { get; set; }
	public ParticipantType ParticipantType { get; set; }
	public PaymentMethodType PaymentMethodType { get; set; }
	public int? PaymentPeriodMonths { get; set; }
	public decimal? PensionBenefit { get; set; }
	public decimal? PensionBenefitDeduction { get; set; }
	public decimal? PeriodicAmountPerMonth { get; set; }
	public PeriodicPaymentType PeriodicPaymentType { get; set; }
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
    public InsuranceCompaniesResponse InsuranceCompany { get; set; }
    public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string UrbanVillage { get; set; }
	public decimal? VoluntaryContribution { get; set; }
	public string ZipCode { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary, BenefitPaymentBeneficiaryResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.BenefitPaymentBeneficiaryId))
            .ForMember(d => d.EmploymentStartDate, opt => opt.MapFrom(s => s.EmploymentStartDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.ParticipantType, opt => opt.MapFrom(s => SetParticipantType(s.ParticipantType)))
            .ForMember(d => d.PaymentMethodType, opt => opt.MapFrom(s => SetPaymentMethodType(s.PaymentMethodType)))
            .ForMember(d => d.PeriodicPaymentType, opt => opt.MapFrom(s => SetPeriodicPaymentType(s.PeriodicPaymentType)));
    }

    private ParticipantType SetParticipantType(string participantType)
    {
        if (Enum.TryParse(participantType, true, out ParticipantType result))
            return result;
        return ParticipantType.None;
    }

    private PaymentMethodType SetPaymentMethodType(string paymentMethodType)
    {
        if (Enum.TryParse(paymentMethodType, true, out PaymentMethodType result))
            return result;
        return PaymentMethodType.None;
    }

    private PeriodicPaymentType SetPeriodicPaymentType(string periodicPaymentType)
    {
        if (Enum.TryParse(periodicPaymentType, true, out PeriodicPaymentType result))
            return result;
        return PeriodicPaymentType.None;
    }
}

