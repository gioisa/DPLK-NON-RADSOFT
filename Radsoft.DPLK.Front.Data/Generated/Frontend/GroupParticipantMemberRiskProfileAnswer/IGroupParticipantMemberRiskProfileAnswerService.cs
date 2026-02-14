namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantMemberRiskProfileAnswerService
{
    Task<ObjectResponse<GroupParticipantMemberRiskProfileAnswerResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantMemberRiskProfileAnswerResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantMemberRiskProfileAnswerRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantMemberRiskProfileAnswerRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

