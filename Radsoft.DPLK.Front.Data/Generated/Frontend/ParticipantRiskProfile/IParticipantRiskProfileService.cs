namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IParticipantRiskProfileService
{
    Task<ObjectResponse<ParticipantRiskProfileResponse>> Get(Guid id);
    Task<ListResponse<ParticipantRiskProfileResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ParticipantRiskProfileRequest request);
    Task<StatusResponse> Edit(Guid id, ParticipantRiskProfileRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

