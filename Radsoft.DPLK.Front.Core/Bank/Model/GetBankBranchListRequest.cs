namespace Radsoft.DPLK.Front.Core.Model;

public class GetBankBranchListRequest : IRequest<ListResponse<BankBranchResponse>>
{
    public long? CoreBankBranchId { get; set; }
    public long CoreBankId { get; set; }
    public string Search { get; set; }
    public int? Start { get; set; }
    public int? Length { get; set; }
}
