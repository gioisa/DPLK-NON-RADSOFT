namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IParticipantRiskProfileAnswerService
{
    Task<ObjectResponse<ParticipantRiskProfileAnswerResponse>> Get(Guid id);
    Task<ListResponse<ParticipantRiskProfileAnswerResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ParticipantRiskProfileAnswerRequest request);
    Task<StatusResponse> Edit(Guid id, ParticipantRiskProfileAnswerRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

