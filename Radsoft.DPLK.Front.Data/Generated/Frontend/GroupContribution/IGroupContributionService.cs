namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupContributionService
{
    Task<ObjectResponse<GroupContributionResponse>> Get(Guid id);
    Task<ListResponse<GroupContributionResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupContributionRequest request);
    Task<StatusResponse> Edit(Guid id, GroupContributionRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

