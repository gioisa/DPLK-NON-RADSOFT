namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IFundPositionService
{
    Task<ObjectResponse<FundPositionResponse>> Get(Guid id);
    Task<ListResponse<FundPositionResponse>> List(ListRequest request);
    Task<StatusResponse> Add(FundPositionRequest request);
    Task<StatusResponse> Edit(Guid id, FundPositionRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

