namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IPtkpstatusSettingService
{
    Task<ObjectResponse<PtkpstatusSettingResponse>> Get(Guid id);
    Task<ListResponse<PtkpstatusSettingResponse>> List(ListRequest request);
    Task<StatusResponse> Add(PtkpstatusSettingRequest request);
    Task<StatusResponse> Edit(Guid id, PtkpstatusSettingRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

