namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IMappingFundMemberItemService
{
    Task<ObjectResponse<MappingFundMemberItemResponse>> Get(Guid id);
    Task<ListResponse<MappingFundMemberItemResponse>> List(ListRequest request);
    Task<StatusResponse> Add(MappingFundMemberItemRequest request);
    Task<StatusResponse> Edit(Guid id, MappingFundMemberItemRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

