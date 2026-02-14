namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IParticipantService
{
    Task<ObjectResponse<ParticipantResponse>> Get(Guid id);
    Task<ListResponse<ParticipantResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ParticipantRequest request);
    Task<StatusResponse> Edit(Guid id, ParticipantRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

