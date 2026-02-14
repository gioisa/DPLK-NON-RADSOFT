namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantRiskProfileService
{
    Task<ObjectResponse<GroupParticipantRiskProfileResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantRiskProfileResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantRiskProfileRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantRiskProfileRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

