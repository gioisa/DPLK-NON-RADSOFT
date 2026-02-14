namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantBankAccountResponse : IMapResponse<ParticipantBankAccountResponse, Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount>
{
	public Guid Id { get; set; }
	public string AccountName { get; set; }
	public string AccountNumber { get; set; }
    public long? CoreBankBranchId { get; set; }
    public string BankBranchName { get; set; }
    public long? CoreBankId { get; set; }
    public string BankName { get; set; }
    public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid ParticipantId { get; set; }
	public long? CoreParticipantBankAccountId { get; set; }
	public long? CoreParticipantId { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount, ParticipantBankAccountResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.ParticipantBankAccountId));
    }
}

