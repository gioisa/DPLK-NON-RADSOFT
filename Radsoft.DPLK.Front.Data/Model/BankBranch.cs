using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class BankBranch : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid BankBranchId { get; set; }
    public long CoreBankBranchId { get; set; }
    public long CoreBankId { get; set; }
    public string Name { get; set; }
    public string AddressLine { get; set; }
    public string Phone1 { get; set; }
    public string Phone2 { get; set; }
    public string Fax1 { get; set; }
    public string Fax2 { get; set; }
    public string Email1 { get; set; }
    public string Email2 { get; set; }
    public string Attn1 { get; set; }
    public string Attn2 { get; set; }
}
