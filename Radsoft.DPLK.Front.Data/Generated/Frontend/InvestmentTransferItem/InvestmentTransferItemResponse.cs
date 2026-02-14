using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class InvestmentTransferItemResponse
{
	public Guid InvestmentTransferItemId { get; set; }
	public long? CoreFundId { get; set; }
	public long? CoreFundToId { get; set; }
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

}

