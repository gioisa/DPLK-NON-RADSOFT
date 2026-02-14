namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IParticipantAddressService
{
    Task<ObjectResponse<ParticipantAddressResponse>> Get(Guid id);
    Task<ListResponse<ParticipantAddressResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ParticipantAddressRequest request);
    Task<StatusResponse> Edit(Guid id, ParticipantAddressRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

