namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IOrganizationService
{
    Task<ObjectResponse<OrganizationResponse>> Get(Guid id);
    Task<ListResponse<OrganizationResponse>> List(ListRequest request);
    Task<StatusResponse> Add(OrganizationRequest request);
    Task<StatusResponse> Edit(Guid id, OrganizationRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

