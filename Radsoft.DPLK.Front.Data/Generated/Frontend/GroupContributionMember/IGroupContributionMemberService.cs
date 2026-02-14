namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupContributionMemberService
{
    Task<ObjectResponse<GroupContributionMemberResponse>> Get(Guid id);
    Task<ListResponse<GroupContributionMemberResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupContributionMemberRequest request);
    Task<StatusResponse> Edit(Guid id, GroupContributionMemberRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

