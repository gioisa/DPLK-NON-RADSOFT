namespace Radsoft.DPLK.Front.Core.Model;

public class UploadGroupParticipantMemberOuterRequest
{
    public Guid GroupParticipantId { get; set; }
    public long CoreGroupParticipantId { get; set; }
    public FileByteModel File { get; set; }
}

public class UploadGroupParticipantMemberRequest : UploadGroupParticipantMemberOuterRequest, IRequest<ObjectResponse<UploadGroupParticipantMemberResponse>>
{
    public Guid UserAccountId { get; set; }
}
