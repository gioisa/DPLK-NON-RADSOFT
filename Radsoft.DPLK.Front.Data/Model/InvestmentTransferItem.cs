using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class InvestmentTransferItem : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid InvestmentTransferItemId { get; set; }
    public Guid InvestmentTransferId { get; set; }
    public long? CoreFundId { get; set; }
    public long? CoreFundToId { get; set; }
    public decimal? GrossAmount { get; set; }
    public decimal? Unit { get; set; }
    public decimal? EmployerUnit { get; set; }
    public decimal? TransferFeeAmount { get; set; }
    public decimal? NetAmount { get; set; }
    public decimal? UnitMaxLimit { get; set; }
    public decimal? EmployerUnitMaxLimit { get; set; }
    public decimal? GrossAmountMaxLimit { get; set; }
    public bool? IsDeleted { get; set; }

    public virtual InvestmentTransfer InvestmentTransfer { get; set; }
}
