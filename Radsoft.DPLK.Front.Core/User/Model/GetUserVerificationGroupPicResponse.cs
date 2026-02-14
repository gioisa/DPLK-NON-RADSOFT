namespace Radsoft.DPLK.Front.Core.Model;

public class GetUserVerificationGroupPicResponse
{
    public long ParticipantGroupId { get; set; }
    public long ParticipantPicId { get; set; }
    public string PicName { get; set; }
    public string PicEmail { get; set; }
    public string PicNip { get; set; }
    public string CompanyName { get; set; }
    public string CompanyEmail { get; set; }
    public string Status { get; set; }
}
