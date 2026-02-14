namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IInvestmentTransferItemService
{
    Task<ObjectResponse<InvestmentTransferItemResponse>> Get(Guid id);
    Task<ListResponse<InvestmentTransferItemResponse>> List(ListRequest request);
    Task<StatusResponse> Add(InvestmentTransferItemRequest request);
    Task<StatusResponse> Edit(Guid id, InvestmentTransferItemRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

