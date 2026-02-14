namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantMemberRiskProfileService
{
    Task<ObjectResponse<GroupParticipantMemberRiskProfileResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantMemberRiskProfileResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantMemberRiskProfileRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantMemberRiskProfileRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

