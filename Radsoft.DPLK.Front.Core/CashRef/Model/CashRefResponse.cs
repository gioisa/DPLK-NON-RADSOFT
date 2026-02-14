namespace Radsoft.DPLK.Front.Core.Model;

public partial class CashRefResponse : IMapResponse<CashRefResponse, Radsoft.DPLK.Front.Data.Model.CashRef>
{
	public Guid Id { get; set; }
	public string BankAccountName { get; set; }
	public string BankAccountNumber { get; set; }
	public long? CoreBankBranchId { get; set; }
    public string BankBranchName { get; set; }
    public long? CoreBankId { get; set; }
    public string BankName { get; set; }
    public long CoreCashRefId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public MasterValueReferenceModel Currency { get; set; }
	public string Name { get; set; }
	public StatusApproval Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.CashRef, CashRefResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.CashRefId));
    }
}

