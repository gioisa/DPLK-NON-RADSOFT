namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IPph21ProgressiveRateService
{
    Task<ObjectResponse<Pph21ProgressiveRateResponse>> Get(Guid id);
    Task<ListResponse<Pph21ProgressiveRateResponse>> List(ListRequest request);
    Task<StatusResponse> Add(Pph21ProgressiveRateRequest request);
    Task<StatusResponse> Edit(Guid id, Pph21ProgressiveRateRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

