namespace Radsoft.DPLK.Front.Core.Model;

public partial class InvestmentTransferItemResponse : IMapResponse<InvestmentTransferItemResponse, Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem>
{
	public Guid Id { get; set; }
	public long? CoreFundId { get; set; }
    public string FundCode { get; set; }
    public string FundName { get; set; }
	public long? CoreFundToId { get; set; }
    public string FundToCode { get; set; }
    public string FundToName { get; set; }
    public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public decimal? EmployerUnit { get; set; }
	public decimal? EmployerUnitMaxLimit { get; set; }
	public decimal? GrossAmount { get; set; }
	public decimal? GrossAmountMaxLimit { get; set; }
	public Guid InvestmentTransferId { get; set; }
	public bool? IsDeleted { get; set; }
	public decimal? NetAmount { get; set; }
	public decimal? TransferFeeAmount { get; set; }
	public decimal? Unit { get; set; }
	public decimal? UnitMaxLimit { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem, InvestmentTransferItemResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.InvestmentTransferItemId));
    }
}

