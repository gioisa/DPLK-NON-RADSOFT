namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IParticipantChangeRequestService
{
    Task<ObjectResponse<ParticipantChangeRequestResponse>> Get(Guid id);
    Task<ListResponse<ParticipantChangeRequestResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ParticipantChangeRequestRequest request);
    Task<StatusResponse> Edit(Guid id, ParticipantChangeRequestRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

