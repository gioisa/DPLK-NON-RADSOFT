namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantMemberBeneficiaryService
{
    Task<ObjectResponse<GroupParticipantMemberBeneficiaryResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantMemberBeneficiaryResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantMemberBeneficiaryRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantMemberBeneficiaryRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

