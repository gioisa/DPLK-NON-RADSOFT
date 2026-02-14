using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantBankAccountResponse
{
	public Guid ParticipantBankAccountId { get; set; }
	public string AccountName { get; set; }
	public string AccountNumber { get; set; }
	public long? CoreBankBranchId { get; set; }
	public long? CoreBankId { get; set; }
	public long? CoreParticipantBankAccountId { get; set; }
	public long? CoreParticipantId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public bool? IsDeleted { get; set; }
	public Guid ParticipantId { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

