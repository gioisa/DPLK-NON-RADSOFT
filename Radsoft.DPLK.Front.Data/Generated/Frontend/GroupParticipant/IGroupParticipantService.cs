namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantService
{
    Task<ObjectResponse<GroupParticipantResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

