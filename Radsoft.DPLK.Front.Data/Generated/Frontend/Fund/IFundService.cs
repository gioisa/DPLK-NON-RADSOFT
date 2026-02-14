namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IFundService
{
    Task<ObjectResponse<FundResponse>> Get(Guid id);
    Task<ListResponse<FundResponse>> List(ListRequest request);
    Task<StatusResponse> Add(FundRequest request);
    Task<StatusResponse> Edit(Guid id, FundRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

