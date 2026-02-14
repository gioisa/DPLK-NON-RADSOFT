using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantBankAccountRequest
{
	public string AccountName { get; set; }
	public string AccountNumber { get; set; }
	public long? CoreBankBranchId { get; set; }
	public long? CoreBankId { get; set; }
	public long? CoreParticipantBankAccountId { get; set; }
	public long? CoreParticipantId { get; set; }
	public bool? IsDeleted { get; set; }
	[Required]
	public Guid ParticipantId { get; set; }

}

