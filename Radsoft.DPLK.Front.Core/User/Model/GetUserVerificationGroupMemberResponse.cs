namespace Radsoft.DPLK.Front.Core.Model;

public class GetUserVerificationGroupMemberResponse
{
    public long ParticipantMemberId { get; set; }
    public long ParticipantGroupId { get; set; }
    public string MemberName { get; set; }
    public string MemberEmail { get; set; }
    public string MemberNip { get; set; }
    public DateTime MemberDateOfBirth { get; set; }
    public string CompanyName { get; set; }
    public string CompanyEmail { get; set; }
    public string Status { get; set; }
}
