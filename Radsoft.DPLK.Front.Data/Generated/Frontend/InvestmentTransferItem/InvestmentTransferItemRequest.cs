using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class InvestmentTransferItemRequest
{
	public long? CoreFundId { get; set; }
	public long? CoreFundToId { get; set; }
	public decimal? EmployerUnit { get; set; }
	public decimal? EmployerUnitMaxLimit { get; set; }
	public decimal? GrossAmount { get; set; }
	public decimal? GrossAmountMaxLimit { get; set; }
	[Required]
	public Guid InvestmentTransferId { get; set; }
	public bool? IsDeleted { get; set; }
	public decimal? NetAmount { get; set; }
	public decimal? TransferFeeAmount { get; set; }
	public decimal? Unit { get; set; }
	public decimal? UnitMaxLimit { get; set; }

}

