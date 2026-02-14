namespace Radsoft.DPLK.Front.App.Client.Services;

public class MappingFundMemberService : IMappingFundMemberService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public MappingFundMemberService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<MappingFundMemberResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<MappingFundMemberResponse>>(HttpMethod.Get, $"/v1/MappingFundMember/get/{id}", null));
    }

    public async Task<ListResponse<MappingFundMemberResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<MappingFundMemberResponse>>(HttpMethod.Post, $"/v1/MappingFundMember/list", request));
    }

    public async Task<StatusResponse> Add(MappingFundMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/MappingFundMember/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, MappingFundMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/MappingFundMember/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/MappingFundMember/delete/{id}", null));
    }

    
}

