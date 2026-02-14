namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IBenefitPaymentService
{
    Task<ObjectResponse<BenefitPaymentResponse>> Get(Guid id);
    Task<ListResponse<BenefitPaymentResponse>> List(ListRequest request);
    Task<StatusResponse> Add(BenefitPaymentRequest request);
    Task<StatusResponse> Edit(Guid id, BenefitPaymentRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

