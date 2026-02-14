namespace Radsoft.DPLK.Front.App.Client.Services;

public interface ITaxSettingService
{
    Task<ObjectResponse<TaxSettingResponse>> Get(Guid id);
    Task<ListResponse<TaxSettingResponse>> List(ListRequest request);
    Task<StatusResponse> Add(TaxSettingRequest request);
    Task<StatusResponse> Edit(Guid id, TaxSettingRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

