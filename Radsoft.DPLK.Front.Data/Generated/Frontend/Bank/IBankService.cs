namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IBankService
{
    Task<ObjectResponse<BankResponse>> Get(Guid id);
    Task<ListResponse<BankResponse>> List(ListRequest request);
    Task<StatusResponse> Add(BankRequest request);
    Task<StatusResponse> Edit(Guid id, BankRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

