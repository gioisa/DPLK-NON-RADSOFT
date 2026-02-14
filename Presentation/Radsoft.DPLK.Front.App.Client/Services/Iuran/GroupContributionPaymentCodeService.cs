namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class GroupContributionPaymentCodeRequest
{
    public Guid GroupParticipantId { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? StartDate { get; set; }
    public decimal? TotalGrossAmount { get; set; }
    public bool IsDraft { get; set; }
}

public class SubmitGroupContributionPaymentCodeRequest
{
    public List<Guid> Ids { get; set; } = [];
}

public class SoftDeleteRangeGroupContributionPaymentCodeRequest
{
    public List<Guid> Ids { get; set; } = [];
}
#endregion

#region Response
public class GroupContributionPaymentCodeResponse
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid GroupParticipantId { get; set; }
    public DateTime? EndDate { get; set; }
    public string PaymentCode { get; set; }
    public DateTime? StartDate { get; set; }
    public StatusApproval Status { get; set; }
    public decimal? TotalGrossAmount { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IGroupContributionPaymentCodeService
{
    Task<ObjectResponse<GroupContributionPaymentCodeResponse>> Get(Guid id);
    Task<ListResponse<GroupContributionPaymentCodeResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupContributionPaymentCodeRequest request);
    Task<StatusResponse> Edit(Guid id, GroupContributionPaymentCodeRequest request);
    Task<StatusResponse> Delete(Guid id);
    Task<ObjectResponse<Dictionary<string, int>>> GetCountStatus(Guid? groupParticipantId);
    Task<StatusResponse> SubmitRange(SubmitGroupContributionPaymentCodeRequest request);
    Task<StatusResponse> SoftDeleteRange(SoftDeleteRangeGroupContributionPaymentCodeRequest request);
}

public class GroupContributionPaymentCodeService : IGroupContributionPaymentCodeService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupContributionPaymentCodeService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupContributionPaymentCodeResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupContributionPaymentCodeResponse>>(HttpMethod.Get, $"/v1/GroupContributionPaymentCode/get/{id}", null));
    }

    public async Task<ListResponse<GroupContributionPaymentCodeResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupContributionPaymentCodeResponse>>(HttpMethod.Post, $"/v1/GroupContributionPaymentCode/list", request));
    }

    public async Task<StatusResponse> Add(GroupContributionPaymentCodeRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupContributionPaymentCode/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupContributionPaymentCodeRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupContributionPaymentCode/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupContributionPaymentCode/delete/{id}", null));
    }

    public async Task<ObjectResponse<Dictionary<string, int>>> GetCountStatus(Guid? groupParticipantId)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<Dictionary<string, int>>>(HttpMethod.Get, $"/v1/GroupContributionPaymentCode/get_count_status?groupParticipantId={groupParticipantId}", null));
    }

    public async Task<StatusResponse> SubmitRange(SubmitGroupContributionPaymentCodeRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupContributionPaymentCode/submit_range", request));
    }

    public async Task<StatusResponse> SoftDeleteRange(SoftDeleteRangeGroupContributionPaymentCodeRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupContributionPaymentCode/delete_range", request));
    }
}
