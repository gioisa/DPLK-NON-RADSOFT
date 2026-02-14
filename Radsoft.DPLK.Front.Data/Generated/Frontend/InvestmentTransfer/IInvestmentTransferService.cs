namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IInvestmentTransferService
{
    Task<ObjectResponse<InvestmentTransferResponse>> Get(Guid id);
    Task<ListResponse<InvestmentTransferResponse>> List(ListRequest request);
    Task<StatusResponse> Add(InvestmentTransferRequest request);
    Task<StatusResponse> Edit(Guid id, InvestmentTransferRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

