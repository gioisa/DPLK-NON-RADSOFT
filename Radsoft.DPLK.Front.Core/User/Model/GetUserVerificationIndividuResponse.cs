namespace Radsoft.DPLK.Front.Core.Model;

public class GetUserVerificationIndividuResponse
{
    public long ParticipantId { get; set; }
    public string ParticipantName { get; set; }
    public string IdCardNumber { get; set; }
    public string PlaceOfBirth { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; }
    public string Religion { get; set; }
    public string Address { get; set; }
    public string Status { get; set; }
}
