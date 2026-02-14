using Radsoft.DPLK.Front.Shared.Model;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

#region Profile
public class BenefitPaymentBeneficiaryProfile : Profile
{
    public BenefitPaymentBeneficiaryProfile()
    {
        CreateMap<BenefitPaymentBeneficiaryResponse, BenefitPaymentBeneficiaryRequest>()
            .ForMember(d => d.ParticipantContribution, opt => opt.MapFrom(s => Math.Round(s.ParticipantContribution ?? 0, 2)))
            .ForMember(d => d.EmployerContribution, opt => opt.MapFrom(s => Math.Round(s.EmployerContribution ?? 0, 2)))
            .ForMember(d => d.VoluntaryContribution, opt => opt.MapFrom(s => Math.Round(s.VoluntaryContribution ?? 0, 2)))
            .ForMember(d => d.InvestmentReturn, opt => opt.MapFrom(s => Math.Round(s.InvestmentReturn ?? 0, 2)))
            .ForMember(d => d.PensionBenefit, opt => opt.MapFrom(s => Math.Round(s.PensionBenefit ?? 0, 2)))
            .ForMember(d => d.PensionBenefitDeduction, opt => opt.MapFrom(s => ((s.PensionBenefitDeduction ?? 0) % 1 == 0) ? (s.PensionBenefitDeduction ?? 0).ToTruncate() : Math.Round(s.PensionBenefitDeduction ?? 0, 2)))
            .ForMember(d => d.PhDp, opt => opt.MapFrom(s => Math.Round(s.PhDp ?? 0, 2)))
            .ForMember(d => d.TotalPensionBenefit, opt => opt.MapFrom(s => Math.Round(s.TotalPensionBenefit ?? 0, 2)))
            .ForMember(d => d.RewardFactor, opt => opt.MapFrom(s => Math.Round(s.RewardFactor ?? 0, 4)))
            .ForMember(d => d.CurrentFactor, opt => opt.MapFrom(s => Math.Round(s.CurrentFactor ?? 0, 4)))
            .ForMember(d => d.LumpSumFactor, opt => opt.MapFrom(s => Math.Round(s.LumpSumFactor ?? 0, 4)))
            .ForMember(d => d.LumpSumPercentage, opt => opt.MapFrom(s => ((s.LumpSumPercentage ?? 0) % 1 == 0) ? (s.LumpSumPercentage ?? 0).ToTruncate() : Math.Round(s.LumpSumPercentage ?? 0, 2)))
            .ForMember(d => d.LumpSumAmount, opt => opt.MapFrom(s => Math.Round(s.LumpSumAmount ?? 0, 2)))
            .ForMember(d => d.LumpSumPensionDeduction, opt => opt.MapFrom(s => ((s.LumpSumPensionDeduction ?? 0) % 1 == 0) ? (s.LumpSumPensionDeduction ?? 0).ToTruncate() : Math.Round(s.LumpSumPensionDeduction ?? 0, 2)))
            .ForMember(d => d.TotalLumpSumPensionBenefit, opt => opt.MapFrom(s => Math.Round(s.TotalLumpSumPensionBenefit ?? 0, 2)))
            .ForMember(d => d.PeriodicPercentage, opt => opt.MapFrom(s => ((s.PeriodicPercentage ?? 0) % 1 == 0) ? (s.PeriodicPercentage ?? 0).ToTruncate() : Math.Round(s.PeriodicPercentage ?? 0, 2)))
            .ForMember(d => d.PeriodicAmountPerMonth, opt => opt.MapFrom(s => Math.Round(s.PeriodicAmountPerMonth ?? 0, 2)))
            .ForMember(d => d.PeriodicPensionDeduction, opt => opt.MapFrom(s => ((s.PeriodicPensionDeduction ?? 0) % 1 == 0) ? (s.PeriodicPensionDeduction ?? 0).ToTruncate() : Math.Round(s.PeriodicPensionDeduction ?? 0, 2)))
            .ForMember(d => d.TotalPeriodicPensionBenefit, opt => opt.MapFrom(s => Math.Round(s.TotalPeriodicPensionBenefit ?? 0, 2)))
            .ForMember(d => d.MonthlyPensionBenefit, opt => opt.MapFrom(s => Math.Round(s.MonthlyPensionBenefit ?? 0, 2)))
            ;

        CreateMap<BenefitPaymentBeneficiaryRequest, BenefitPaymentBeneficiaryResponse>();
    }
}
#endregion

#region Request
public class BenefitPaymentBeneficiaryRequest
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
    public MasterValueReferenceModel DistrictObj { get; set; }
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
    public MasterValueReferenceModel MunicipalObj { get; set; }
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
    public MasterValueReferenceModel ProvinceObj { get; set; }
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
    public MasterValueReferenceModel UrbanVillageObj { get; set; }
    public decimal? VoluntaryContribution { get; set; }
    public string ZipCode { get; set; }
}

public class GetAccumulatedContributionsRequest
{
    public DateOnly TransactionDate { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public long CoreParticipantId { get; set; }
    public long CoreProductId { get; set; }
    public string BeneficaryType { get; set; }
}
#endregion

#region Response
public class BenefitPaymentBeneficiaryResponse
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
}

public class GetAccumulatedContributionsResponse
{
    public decimal? ParticipantContribution { get; set; }
    public decimal? EmployerContribution { get; set; }
    public decimal? VoluntaryContribution { get; set; }
    public decimal? InvestmentReturn { get; set; }
    public decimal? PensionBenefit { get; set; }
}
#endregion

public interface IBenefitPaymentBeneficiaryService
{
    Task<ObjectResponse<BenefitPaymentBeneficiaryResponse>> Get(Guid id);
    Task<ListResponse<BenefitPaymentBeneficiaryResponse>> List(ListRequest request);
    Task<ObjectResponse<Guid>> Add(BenefitPaymentBeneficiaryRequest request);
    Task<StatusResponse> Edit(Guid id, BenefitPaymentBeneficiaryRequest request);
    Task<StatusResponse> Delete(Guid id);
    Task<ObjectResponse<GetAccumulatedContributionsResponse>> AccumulatedContributions(GetAccumulatedContributionsRequest request);
}

public class BenefitPaymentBeneficiaryService : IBenefitPaymentBeneficiaryService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public BenefitPaymentBeneficiaryService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<BenefitPaymentBeneficiaryResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<BenefitPaymentBeneficiaryResponse>>(HttpMethod.Get, $"/v1/BenefitPaymentBeneficiary/get/{id}", null));
    }

    public async Task<ListResponse<BenefitPaymentBeneficiaryResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<BenefitPaymentBeneficiaryResponse>>(HttpMethod.Post, $"/v1/BenefitPaymentBeneficiary/list", request));
    }

    public async Task<ObjectResponse<Guid>> Add(BenefitPaymentBeneficiaryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<Guid>>(HttpMethod.Post, $"/v1/BenefitPaymentBeneficiary/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, BenefitPaymentBeneficiaryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/BenefitPaymentBeneficiary/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/BenefitPaymentBeneficiary/delete/{id}", null));
    }

    public async Task<ObjectResponse<GetAccumulatedContributionsResponse>> AccumulatedContributions(GetAccumulatedContributionsRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GetAccumulatedContributionsResponse>>(HttpMethod.Post, $"/v1/BenefitPaymentBeneficiary/accumulated_contributions", request));
    }
}
