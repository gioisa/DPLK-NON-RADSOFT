namespace Radsoft.DPLK.Front.App.Client.Services;

#region Response
public class FundResponse
{
    public Guid Id { get; set; }
    public long CoreFundId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string Description { get; set; }
    public DateTime? DueDate { get; set; }
    public MasterValueReferenceModel Currency { get; set; }
    public MasterValueReferenceModel FundType { get; set; }
    public MasterValueReferenceModel RiskAppetite { get; set; }
    public string Name { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IFundService
{
    Task<ObjectResponse<FundResponse>> Get(Guid id);
    Task<ListResponse<FundResponse>> List(ListRequest request);
}

public class FundService : IFundService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public FundService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<FundResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<FundResponse>>(HttpMethod.Get, $"/v1/Fund/get/{id}", null));
    }

    public async Task<ListResponse<FundResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<FundResponse>>(HttpMethod.Post, $"/v1/Fund/list", request));
    }
}
