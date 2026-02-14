namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantAddressService
{
    Task<ObjectResponse<GroupParticipantAddressResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantAddressResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantAddressRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantAddressRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

