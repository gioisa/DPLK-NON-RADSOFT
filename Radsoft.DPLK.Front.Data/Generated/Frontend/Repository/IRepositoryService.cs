namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IRepositoryService
{
    Task<ObjectResponse<RepositoryResponse>> Get(Guid id);
    Task<ListResponse<RepositoryResponse>> List(ListRequest request);
    Task<StatusResponse> Add(RepositoryRequest request);
    Task<StatusResponse> Edit(Guid id, RepositoryRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

