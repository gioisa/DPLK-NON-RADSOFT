namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IActuarialService
{
    Task<ObjectResponse<ActuarialResponse>> Get(Guid id);
    Task<ListResponse<ActuarialResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ActuarialRequest request);
    Task<StatusResponse> Edit(Guid id, ActuarialRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

