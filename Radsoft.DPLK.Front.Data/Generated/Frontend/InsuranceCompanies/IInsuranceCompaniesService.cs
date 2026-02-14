namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IInsuranceCompaniesService
{
    Task<ObjectResponse<InsuranceCompaniesResponse>> Get(Guid id);
    Task<ListResponse<InsuranceCompaniesResponse>> List(ListRequest request);
    Task<StatusResponse> Add(InsuranceCompaniesRequest request);
    Task<StatusResponse> Edit(Guid id, InsuranceCompaniesRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

