namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantRiskProfileAnswerService
{
    Task<ObjectResponse<GroupParticipantRiskProfileAnswerResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantRiskProfileAnswerResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantRiskProfileAnswerRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantRiskProfileAnswerRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

