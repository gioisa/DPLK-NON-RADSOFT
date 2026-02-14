namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class MappingFundMemberItemRequest
{
    public long? CoreFundId { get; set; }
    public Guid? MappingFundMemberId { get; set; }
    public int? Persentase { get; set; }
}
#endregion

#region Response
public class MappingFundMemberItemResponse
{
    public Guid Id { get; set; }
    public long? CoreFundId { get; set; }
    public string FundName { get; set; }
    public string FundDescription { get; set; }
    public MasterValueReferenceModel FundType { get; set; }
    public MasterValueReferenceModel FundCurrency { get; set; }
    public MasterValueReferenceModel FundRisk { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid MappingFundMemberId { get; set; }
    public int? Persentase { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IMappingFundMemberItemService
{
    Task<ObjectResponse<MappingFundMemberItemResponse>> Get(Guid id);
    Task<ListResponse<MappingFundMemberItemResponse>> List(ListRequest request);
    Task<StatusResponse> Add(MappingFundMemberItemRequest request);
    Task<StatusResponse> Edit(Guid id, MappingFundMemberItemRequest request);
    Task<StatusResponse> Delete(Guid id);
}

public class MappingFundMemberItemService : IMappingFundMemberItemService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public MappingFundMemberItemService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<MappingFundMemberItemResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<MappingFundMemberItemResponse>>(HttpMethod.Get, $"/v1/MappingFundMemberItem/get/{id}", null));
    }

    public async Task<ListResponse<MappingFundMemberItemResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<MappingFundMemberItemResponse>>(HttpMethod.Post, $"/v1/MappingFundMemberItem/list", request));
    }

    public async Task<StatusResponse> Add(MappingFundMemberItemRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/MappingFundMemberItem/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, MappingFundMemberItemRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/MappingFundMemberItem/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/MappingFundMemberItem/delete/{id}", null));
    }
}
