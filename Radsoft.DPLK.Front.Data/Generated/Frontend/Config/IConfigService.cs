namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IConfigService
{
    Task<ObjectResponse<ConfigResponse>> Get(string id);
    Task<ListResponse<ConfigResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ConfigRequest request);
    Task<StatusResponse> Edit(string id, ConfigRequest request);
    Task<StatusResponse> Delete (string id);
    
}

