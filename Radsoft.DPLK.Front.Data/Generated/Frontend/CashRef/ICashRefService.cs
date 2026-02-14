namespace Radsoft.DPLK.Front.App.Client.Services;

public interface ICashRefService
{
    Task<ObjectResponse<CashRefResponse>> Get(Guid id);
    Task<ListResponse<CashRefResponse>> List(ListRequest request);
    Task<StatusResponse> Add(CashRefRequest request);
    Task<StatusResponse> Edit(Guid id, CashRefRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

