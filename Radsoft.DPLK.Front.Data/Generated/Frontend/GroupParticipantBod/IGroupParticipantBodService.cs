namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantBodService
{
    Task<ObjectResponse<GroupParticipantBodResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantBodResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantBodRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantBodRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

