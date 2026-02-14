namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IParticipantInvestmentService
{
    Task<ObjectResponse<ParticipantInvestmentResponse>> Get(Guid id);
    Task<ListResponse<ParticipantInvestmentResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ParticipantInvestmentRequest request);
    Task<StatusResponse> Edit(Guid id, ParticipantInvestmentRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

