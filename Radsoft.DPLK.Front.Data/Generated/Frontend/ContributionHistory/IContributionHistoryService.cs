namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IContributionHistoryService
{
    Task<ObjectResponse<ContributionHistoryResponse>> Get(Guid id);
    Task<ListResponse<ContributionHistoryResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ContributionHistoryRequest request);
    Task<StatusResponse> Edit(Guid id, ContributionHistoryRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

