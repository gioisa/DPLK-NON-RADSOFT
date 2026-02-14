using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class ContributionHistory : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid ContributionHistoryId { get; set; }
    public long CoreContributionId { get; set; }
    public DateOnly Date { get; set; }
    public long CoreParticipantId { get; set; }
    public string ParticipantType { get; set; }
    public long CoreProductId { get; set; }
    public string MvContributionType { get; set; }
    public decimal? EmployerGrossAmount { get; set; }
    public decimal? GrossAmount { get; set; }
    public decimal? RegistrationFee { get; set; }
    public string MvContributionFeeType { get; set; }
    public decimal? ContributionFee { get; set; }
    public decimal? EmployerNetAmount { get; set; }
    public decimal? NetAmount { get; set; }
    public long CoreCashRefId { get; set; }
    public string BankInformation { get; set; }
    public string Status { get; set; }
}
