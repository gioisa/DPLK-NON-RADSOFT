namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IParticipantBankAccountService
{
    Task<ObjectResponse<ParticipantBankAccountResponse>> Get(Guid id);
    Task<ListResponse<ParticipantBankAccountResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ParticipantBankAccountRequest request);
    Task<StatusResponse> Edit(Guid id, ParticipantBankAccountRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

