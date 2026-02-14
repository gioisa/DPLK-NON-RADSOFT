namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantBeneficiaryService
{
    Task<ObjectResponse<GroupParticipantBeneficiaryResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantBeneficiaryResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantBeneficiaryRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantBeneficiaryRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

