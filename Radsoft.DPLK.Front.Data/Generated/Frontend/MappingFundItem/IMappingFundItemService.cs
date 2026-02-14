namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IMappingFundItemService
{
    Task<ObjectResponse<MappingFundItemResponse>> Get(Guid id);
    Task<ListResponse<MappingFundItemResponse>> List(ListRequest request);
    Task<StatusResponse> Add(MappingFundItemRequest request);
    Task<StatusResponse> Edit(Guid id, MappingFundItemRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

