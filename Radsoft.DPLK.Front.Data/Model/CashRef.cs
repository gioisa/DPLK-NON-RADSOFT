using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class CashRef : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid CashRefId { get; set; }
    public long CoreCashRefId { get; set; }
    public string Name { get; set; }
    public string MvCurrency { get; set; }
    public long? CoreBankBranchId { get; set; }
    public string BankAccountName { get; set; }
    public string BankAccountNumber { get; set; }
    public long? CoreBankId { get; set; }
    public string Status { get; set; }
}
