namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IParticipantBeneficiaryService
{
    Task<ObjectResponse<ParticipantBeneficiaryResponse>> Get(Guid id);
    Task<ListResponse<ParticipantBeneficiaryResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ParticipantBeneficiaryRequest request);
    Task<StatusResponse> Edit(Guid id, ParticipantBeneficiaryRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

