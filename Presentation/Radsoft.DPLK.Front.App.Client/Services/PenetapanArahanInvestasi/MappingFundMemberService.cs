namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class MappingFundMemberRequest
{
    public long? CoreGroupParticipantMemberId { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public Guid? MappingFundId { get; set; }
}
public class MappingFundMemberWithItemsRequest : MappingFundMemberRequest
{
    public List<MappingFundMemberItemRequest> Items { get; set; } = [];
}
public class MappingFundMemberVerificationRequest
{
    public Guid MappingFundMemberId { get; set; }
    public StatusApproval Status { get; set; }
}
#endregion

#region Response
public class MappingFundMemberResponse
{
    public Guid Id { get; set; }
    public long? CoreGroupParticipantMemberId { get; set; }
    public string GroupParticipantMemberName { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public Guid MappingFundId { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IMappingFundMemberService
{
    Task<ObjectResponse<MappingFundMemberResponse>> Get(Guid id);
    Task<ListResponse<MappingFundMemberResponse>> List(ListRequest request);
    Task<StatusResponse> Add(MappingFundMemberRequest request);
    Task<StatusResponse> AddWithItems(MappingFundMemberWithItemsRequest request);
    Task<StatusResponse> Edit(Guid id, MappingFundMemberRequest request);
    Task<StatusResponse> Delete(Guid id);
    Task<StatusResponse> Verification(MappingFundMemberVerificationRequest request);
}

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

    public async Task<StatusResponse> AddWithItems(MappingFundMemberWithItemsRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/MappingFundMember/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, MappingFundMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/MappingFundMember/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/MappingFundMember/delete/{id}", null));
    }

    public async Task<StatusResponse> Verification(MappingFundMemberVerificationRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/MappingFundMember/verification", request));
    }
}
