namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantInvestmentService
{
    Task<ObjectResponse<GroupParticipantInvestmentResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantInvestmentResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantInvestmentRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantInvestmentRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

