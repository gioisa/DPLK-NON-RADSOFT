namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IMappingFundMemberService
{
    Task<ObjectResponse<MappingFundMemberResponse>> Get(Guid id);
    Task<ListResponse<MappingFundMemberResponse>> List(ListRequest request);
    Task<StatusResponse> Add(MappingFundMemberRequest request);
    Task<StatusResponse> Edit(Guid id, MappingFundMemberRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

