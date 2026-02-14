namespace Radsoft.DPLK.Front.Core.Model;

public class GetBankListRequest : IRequest<ListResponse<BankResponse>>
{
    public long? CoreBankId { get; set; }
    public string Search { get; set; }
    public int? Start { get; set; }
    public int? Length { get; set; }
}
