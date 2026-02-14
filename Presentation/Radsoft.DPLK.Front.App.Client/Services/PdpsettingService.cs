namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class GetPDPByOrganizationRequest
{
    public long OrganizationId { get; set; }
    public DateTime EffectiveDate { get; set; }
}
#endregion

#region Response
public class PdpSettingDetailResult
{
    public long Id { get; set; }
    public DateOnly EffectiveDate { get; set; }
    public long OrganizationId { get; set; }
    public string OrganizationName { get; set; }
    public int NormalRetirementAge { get; set; }
    public int MinimumWorkingPeriodforRetirement { get; set; }
    public decimal MaximumAmountforLumpSum { get; set; }
    public decimal MaxPartialPaymentPercentAge { get; set; }
    public int PartialPaymentYearInterval { get; set; }
    public int MaxTransactionNumberforPartialPayment { get; set; }
    public int MinimumWorkingPeriodforPartialPayment { get; set; }
    public string CalculationOfWorkingPeriodType { get; set; }
    public int CalculationOfWorkingPeriodValue { get; set; }
    public int LifeCycleMinimumAgeLimit { get; set; }
    public int LifeCycleMaximumAgeLimit { get; set; }
    public decimal RewardFactorPercentage { get; set; }
    public int EarlyRetirementMinimumAgePOJK27 { get; set; }
    public int EarlyRetirementMinimumAgePOJK60 { get; set; }
    public decimal EarlyRetirementPenalty { get; set; }
    public decimal MinimumWithdrawalLumpSumPostponedRetirement { get; set; }
    public decimal MinimumWithdrawalLumpSumWidower { get; set; }
    public decimal MinimumWithdrawalLumpSumChild { get; set; }
    public int MaximumAgeLimitForChildren { get; set; }
    public decimal DisabilitiesPenaltyValue { get; set; }
    public string TypesPensionProgramsAllowed { get; set; }
    public int MinimumWorkPeriodforContributionRefund { get; set; }
    public bool IsBenefitRefundOnlyForParticipantContribution { get; set; }
    public decimal PenaltyforContributionRefund { get; set; }
    public int MonthlyPeriodicPayment { get; set; }
    public int MonthlyAnnuityPeriodicPayment { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime CreateAt { get; set; }
    public string CreateBy { get; set; }
}
public class PdpsettingResponse
{
    public Guid Id { get; set; }
    public long? CoreOrganizationId { get; set; }
    public long? CorePdpsettingId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateOnly? EffectiveDate { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IPdpsettingService
{
    Task<ObjectResponse<PdpsettingResponse>> Get(Guid id);
    Task<ListResponse<PdpsettingResponse>> List(ListRequest request);
    Task<ObjectResponse<PdpSettingDetailResult>> GetByOrganization(GetPDPByOrganizationRequest request);
}

public class PdpsettingService : IPdpsettingService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public PdpsettingService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<PdpsettingResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<PdpsettingResponse>>(HttpMethod.Get, $"/v1/Pdpsetting/get/{id}", null));
    }

    public async Task<ListResponse<PdpsettingResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<PdpsettingResponse>>(HttpMethod.Post, $"/v1/Pdpsetting/list", request));
    }
    public async Task<ObjectResponse<PdpSettingDetailResult>> GetByOrganization(GetPDPByOrganizationRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<PdpSettingDetailResult>>(HttpMethod.Post, $"/v1/Pdpsetting/get_by_organization", request));
    }
}
