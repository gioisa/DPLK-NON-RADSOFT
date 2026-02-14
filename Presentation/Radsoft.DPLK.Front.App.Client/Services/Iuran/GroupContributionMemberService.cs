using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class GroupContributionMemberRequest
{
    public decimal? EmployerGrossAmount { get; set; }
    public decimal? GrossAmount { get; set; }
    public decimal? ContributionFeeValue { get; set; }
    public decimal? RegistrationFee { get; set; }
    public decimal? EmployerNetAmount { get; set; }
    public decimal? NetAmount { get; set; }
    [Required]
    public Guid GroupContributionId { get; set; }
    [Required]
    public Guid GroupParticipantMemberId { get; set; }
}

public class DeleteRangeGroupContributionMemberRequest
{
    public Guid GroupContributionId { get; set; }
    public List<Guid> Ids { get; set; } = [];
}
#endregion

#region Response
public class GroupContributionMemberResponse
{
    public Guid Id { get; set; }
    public decimal? ContributionFeeValue { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public decimal? EmployerGrossAmount { get; set; }
    public decimal? EmployerNetAmount { get; set; }
    public decimal? GrossAmount { get; set; }
    public Guid GroupContributionId { get; set; }
    public Guid GroupParticipantMemberId { get; set; }
    public decimal? NetAmount { get; set; }
    public decimal? RegistrationFee { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string Nip { get; set; }
    public string Name { get; set; }
}
#endregion

public interface IGroupContributionMemberService
{
    Task<ObjectResponse<GroupContributionMemberResponse>> Get(Guid id);
    Task<ListResponse<GroupContributionMemberResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupContributionMemberRequest request);
    Task<StatusResponse> Edit(Guid id, GroupContributionMemberRequest request);
    Task<StatusResponse> Delete(Guid id);
    Task<StatusResponse> DeleteRange(DeleteRangeGroupContributionMemberRequest request);
}

public class GroupContributionMemberService : IGroupContributionMemberService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupContributionMemberService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupContributionMemberResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupContributionMemberResponse>>(HttpMethod.Get, $"/v1/GroupContributionMember/get/{id}", null));
    }

    public async Task<ListResponse<GroupContributionMemberResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupContributionMemberResponse>>(HttpMethod.Post, $"/v1/GroupContributionMember/list", request));
    }

    public async Task<StatusResponse> Add(GroupContributionMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupContributionMember/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupContributionMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupContributionMember/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupContributionMember/delete/{id}", null));
    }

    public async Task<StatusResponse> DeleteRange(DeleteRangeGroupContributionMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupContributionMember/delete_range", request));
    }
}
