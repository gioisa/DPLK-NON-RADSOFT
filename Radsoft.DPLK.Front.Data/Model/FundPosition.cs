using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class FundPosition : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid FundPositionId { get; set; }
    public long CoreFundPositionId { get; set; }
    public long? CoreEndDayTrailsId { get; set; }
    public DateOnly? Date { get; set; }
    public string ParticipantType { get; set; }
    public long? CoreParticipantId { get; set; }
    public long? CoreProductId { get; set; }
    public long? CoreFundId { get; set; }
    public decimal? AvgPrice { get; set; }
    public decimal? Nav { get; set; }
    public decimal? EmployerUnit { get; set; }
    public decimal? Unit { get; set; }
    public decimal? EmployerAmount { get; set; }
    public decimal? Amount { get; set; }
    public decimal? EmployerMarketValue { get; set; }
    public decimal? MarketValue { get; set; }
    public decimal? EmployerUnrealized { get; set; }
    public decimal? Unrealized { get; set; }
    public string Status { get; set; }
    public string SourceOfFundType { get; set; }
}
