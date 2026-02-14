using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class SubmitParticipantChangeRequestRequest
{
    public long CoreParticipantId { get; set; }
    public string DataChange { get; set; }
    public Guid ParticipantId { get; set; }
    public ParticipantType ParticipantType { get; set; }
}

public class ApprovalParticipantChangeRequestRequest
{
    public Guid Id { get; set; }
    public bool IsApprove { get; set; }
    public string NotesApproval { get; set; }
}
#endregion

#region Response
public class ParticipantChangeRequestResponse
{
    public Guid Id { get; set; }
    public long CoreParticipantId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid ParticipantId { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IParticipantChangeRequestService
{
    Task<ListResponse<ParticipantChangeRequestResponse>> List(ListRequest request);
    Task<ObjectResponse<string>> GetDataChange(Guid id);
    Task<StatusResponse> Submit(SubmitParticipantChangeRequestRequest request);
    Task<StatusResponse> Approval(ApprovalParticipantChangeRequestRequest request);
}

public class ParticipantChangeRequestService : IParticipantChangeRequestService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ParticipantChangeRequestService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ListResponse<ParticipantChangeRequestResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ParticipantChangeRequestResponse>>(HttpMethod.Post, $"/v1/ParticipantChangeRequest/list", request));
    }

    public async Task<ObjectResponse<string>> GetDataChange(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<string>>(HttpMethod.Get, $"/v1/ParticipantChangeRequest/get_data_change/{id}", null));
    }

    public async Task<StatusResponse> Submit(SubmitParticipantChangeRequestRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ParticipantChangeRequest/submit", request));
    }

    public async Task<StatusResponse> Approval(ApprovalParticipantChangeRequestRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ParticipantChangeRequest/approval", request));
    }
}
