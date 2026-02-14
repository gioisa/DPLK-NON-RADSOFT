namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IBankBranchService
{
    Task<ObjectResponse<BankBranchResponse>> Get(Guid id);
    Task<ListResponse<BankBranchResponse>> List(ListRequest request);
    Task<StatusResponse> Add(BankBranchRequest request);
    Task<StatusResponse> Edit(Guid id, BankBranchRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

