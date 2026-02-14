using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class Fund : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid FundId { get; set; }
    public long CoreFundId { get; set; }
    public string FundCode { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string MvFundType { get; set; }
    public string MvCurrency { get; set; }
    public string MvRiskAppetite { get; set; }
    public DateOnly? DueDate { get; set; }
    public string Status { get; set; }
}
