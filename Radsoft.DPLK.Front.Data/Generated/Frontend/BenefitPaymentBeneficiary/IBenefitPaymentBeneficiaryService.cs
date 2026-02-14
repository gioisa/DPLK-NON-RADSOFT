namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IBenefitPaymentBeneficiaryService
{
    Task<ObjectResponse<BenefitPaymentBeneficiaryResponse>> Get(Guid id);
    Task<ListResponse<BenefitPaymentBeneficiaryResponse>> List(ListRequest request);
    Task<StatusResponse> Add(BenefitPaymentBeneficiaryRequest request);
    Task<StatusResponse> Edit(Guid id, BenefitPaymentBeneficiaryRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

