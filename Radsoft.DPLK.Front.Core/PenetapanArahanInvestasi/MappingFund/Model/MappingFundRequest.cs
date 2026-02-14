namespace Radsoft.DPLK.Front.Core.Model;

public partial class MappingFundRequest
{
	public long? CoreParticipantId { get; set; }
	public DateTime? EffectiveDate { get; set; }
	public string RiskAppetiteCode { get; set; }
	public ParticipantType ParticipantType { get; set; }
    public bool IsPIC { get; set; }
    public List<MappingFundItemRequest> Items { get; set; } = [];
    public List<MappingFundMemberWithItemsRequest> Members { get; set; } = [];

}

public class MappingFundMemberWithItemsRequest : MappingFundMemberRequest
{
}