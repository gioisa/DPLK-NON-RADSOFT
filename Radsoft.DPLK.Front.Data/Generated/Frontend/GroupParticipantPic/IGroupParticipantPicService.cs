namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantPicService
{
    Task<ObjectResponse<GroupParticipantPicResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantPicResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantPicRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantPicRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

