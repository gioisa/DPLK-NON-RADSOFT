namespace Radsoft.DPLK.Front.Shared.Model;

public class LoggedUserModel
{
    public LoggedUserInfoModel User { get; set; }
    public DateTime ExpiredAt { get; set; }
    public string RawToken { get; set; }
    public string RefreshToken { get; set; }
}

public class LoggedUserInfoModel
{
    public Guid UserAccountId { get; set; }
    public UserRole Role { get; set; }
    public string Email { get; set; }
    public string ParticipantName { get; set; }
    public string CompanyName { get; set; }
    public StatusApproval StatusParticipant { get; set; }
    public bool IsPic { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public long CoreParticipantId { get; set; }
    public long CoreGroupParticipantId { get; set; }
    public long CoreGroupParticipantMemberId { get; set; } // if ispic true from GroupParticipantPic else GroupParticipantMember
    public long CoreProductId { get; set; }
    public string ProductCode { get; set; }
    public string ProductName { get; set; }
    public long CoreOrganizationId { get; set; }
    public string OrganizationName { get; set; }
    public Guid ParticipantId { get; set; }
    public Guid GroupParticipantId { get; set; }
    public Guid GroupParticipantMemberId { get; set; } // if ispic true from GroupParticipantPic else GroupParticipantMember
}
