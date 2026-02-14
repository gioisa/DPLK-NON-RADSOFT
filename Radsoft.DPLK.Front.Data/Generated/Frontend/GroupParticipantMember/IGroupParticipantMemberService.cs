namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupParticipantMemberService
{
    Task<ObjectResponse<GroupParticipantMemberResponse>> Get(Guid id);
    Task<ListResponse<GroupParticipantMemberResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupParticipantMemberRequest request);
    Task<StatusResponse> Edit(Guid id, GroupParticipantMemberRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

