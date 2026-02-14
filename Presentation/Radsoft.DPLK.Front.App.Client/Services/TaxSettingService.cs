namespace Radsoft.DPLK.Front.App.Client.Services;

#region Response
public class TaxSettingResponse
{
    public Guid Id { get; set; }
    public long? CoreTaxSettingId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateOnly? EffectiveDate { get; set; }
    public bool? IsContributionReturnFreeofTax { get; set; }
    public bool? IsDeathRetirementBenefitsFreeofTax { get; set; }
    public decimal? PphFinalRate { get; set; }
    public decimal? Ptkpfinal { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class PtkpstatusSettingResponse
{
    public Guid Id { get; set; }
    public long? CorePtkpstatusSettingId { get; set; }
    public long? CoreTaxSettingId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string Description { get; set; }
    public bool? IsDeleted { get; set; }
    public decimal? Nominal { get; set; }
    public string StatusType { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class Pph21ProgressiveRateResponse
{
    public Guid Id { get; set; }
    public long? CorePph21ProgressiveRateId { get; set; }
    public long? CoreTaxSettingId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public decimal? EndValue { get; set; }
    public bool? IsDeleted { get; set; }
    public decimal? StartValue { get; set; }
    public decimal? TaxRatePercent { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface ITaxSettingService
{
    Task<ListResponse<TaxSettingResponse>> List(ListRequest request);
    Task<ListResponse<PtkpstatusSettingResponse>> PtkpStatusSettingList(ListRequest request);
    Task<ListResponse<Pph21ProgressiveRateResponse>> Pph21ProgressiveRateList(ListRequest request);
}

public class TaxSettingService : ITaxSettingService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public TaxSettingService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }

    #endregion

    public async Task<ListResponse<TaxSettingResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<TaxSettingResponse>>(HttpMethod.Post, $"/v1/TaxSetting/list", request));
    }

    public async Task<ListResponse<PtkpstatusSettingResponse>> PtkpStatusSettingList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<PtkpstatusSettingResponse>>(HttpMethod.Post, $"/v1/TaxSetting/ptkp_status_setting_list", request));
    }

    public async Task<ListResponse<Pph21ProgressiveRateResponse>> Pph21ProgressiveRateList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<Pph21ProgressiveRateResponse>>(HttpMethod.Post, $"/v1/TaxSetting/pph21_progressive_rate_list", request));
    }
}
