namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantShareholderService
{
    Task<ObjectResponse<GroupParticipantShareholderResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantShareholderResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantShareholderRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantShareholderRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

