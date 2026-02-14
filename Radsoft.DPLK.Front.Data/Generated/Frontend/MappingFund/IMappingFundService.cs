namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IMappingFundService
{
    Task<ObjectResponse<MappingFundResponse>> Get(Guid id);
    Task<ListResponse<MappingFundResponse>> List(ListRequest request);
    Task<StatusResponse> Add(MappingFundRequest request);
    Task<StatusResponse> Edit(Guid id, MappingFundRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

