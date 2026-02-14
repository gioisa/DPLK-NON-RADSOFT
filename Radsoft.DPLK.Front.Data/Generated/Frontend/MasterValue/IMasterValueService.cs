namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IMasterValueService
{
    Task<ObjectResponse<MasterValueResponse>> Get(Guid id);
    Task<ListResponse<MasterValueResponse>> List(ListRequest request);
    Task<StatusResponse> Add(MasterValueRequest request);
    Task<StatusResponse> Edit(Guid id, MasterValueRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

