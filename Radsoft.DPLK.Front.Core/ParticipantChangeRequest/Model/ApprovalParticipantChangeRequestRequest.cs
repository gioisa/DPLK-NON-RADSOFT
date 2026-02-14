namespace Radsoft.DPLK.Front.Core.Model;

public class ApprovalParticipantChangeRequestOuterRequest
{
    public Guid Id { get; set; }
    public bool IsApprove { get; set; }
    public string NotesApproval { get; set; }
}

public class ApprovalParticipantChangeRequestRequest : ApprovalParticipantChangeRequestOuterRequest, IRequest<StatusResponse>
{
    public Guid UserAccountId { get; set; }
}
