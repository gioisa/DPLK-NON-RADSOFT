namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantBankAccountRequest
{
	public string AccountName { get; set; }
	public string AccountNumber { get; set; }
    public long? BankBranchId { get; set; }
    public long? BankId { get; set; }
    public Guid ParticipantId { get; set; }
}

