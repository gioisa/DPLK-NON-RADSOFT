namespace Radsoft.DPLK.Front.App.Client.Services;

#region Response
public class FundPositionResponse
{
    public Guid Id { get; set; }
    public decimal? Amount { get; set; }
    public decimal? AvgPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? Date { get; set; }
    public decimal? EmployerAmount { get; set; }
    public decimal? EmployerMarketValue { get; set; }
    public decimal? EmployerUnit { get; set; }
    public decimal? EmployerUnrealized { get; set; }
    public long? CoreEndDayTrailsId { get; set; }
    public long? CoreFundId { get; set; }
    public string FundName { get; set; }
    public string FundCurrency { get; set; }
    public long CoreFundPositionId { get; set; }
    public decimal? MarketValue { get; set; }
    public decimal? Nav { get; set; }
    public long? CoreParticipantId { get; set; }
    public string ParticipantName { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public long? CoreProductId { get; set; }
    public StatusApproval Status { get; set; }
    public decimal? Unit { get; set; }
    public decimal? Unrealized { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public SourceOfFundType SourceOfFundType { get; set; }
}
#endregion

public interface IFundPositionService
{
    Task<ListResponse<FundPositionResponse>> List(ListRequest request);
}

public class FundPositionService : IFundPositionService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;
    public FundPositionService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ListResponse<FundPositionResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<FundPositionResponse>>(HttpMethod.Post, $"/v1/FundPosition/list", request));
    }
}
