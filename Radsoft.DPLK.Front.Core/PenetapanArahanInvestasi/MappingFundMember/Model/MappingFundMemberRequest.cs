using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class MappingFundMemberRequest
{
	public long? CoreGroupParticipantMemberId { get; set; }
	public DateTime? EffectiveDate { get; set; }
	public Guid? MappingFundId { get; set; }
    public List<MappingFundMemberItemRequest> Items { get; set; } = [];
}

