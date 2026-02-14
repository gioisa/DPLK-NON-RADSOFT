namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class MappingFundRequest
{
    public long? CoreParticipantId { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public string RiskAppetiteCode { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public bool IsPIC { get; set; }
    public List<MappingFundItemRequest> Items { get; set; } = [];
    public List<MappingFundMemberWithItemsRequest> Members { get; set; } = [];
}
#endregion

#region Response
public class MappingFundResponse
{
    public Guid Id { get; set; }
    public long? CoreParticipantId { get; set; }
    public string ParticipantName { get; set; }
    public string ParticipantNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public MasterValueReferenceModel RiskAppetite { get; set; }
    public List<MappingFundItemResponse> FundItems { get; set; } = [];
    public List<MappingFundMemberResponse> FundMembers { get; set; } = [];
    public ParticipantType ParticipantType { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IMappingFundService
{
    Task<ObjectResponse<MappingFundResponse>> Get(Guid id);
    Task<ListResponse<MappingFundResponse>> List(ListRequest request);
    Task<StatusResponse> Add(MappingFundRequest request);
    Task<StatusResponse> Edit(Guid id, MappingFundRequest request);
    Task<StatusResponse> Delete(Guid id);
}

public class MappingFundService : IMappingFundService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public MappingFundService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<MappingFundResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<MappingFundResponse>>(HttpMethod.Get, $"/v1/MappingFund/get/{id}", null));
    }

    public async Task<ListResponse<MappingFundResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<MappingFundResponse>>(HttpMethod.Post, $"/v1/MappingFund/list", request));
    }

    public async Task<StatusResponse> Add(MappingFundRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/MappingFund/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, MappingFundRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/MappingFund/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/MappingFund/delete/{id}", null));
    }
}
