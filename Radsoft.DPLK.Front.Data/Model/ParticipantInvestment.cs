using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class ParticipantInvestment : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid ParticipantInvestmentId { get; set; }
    public Guid ParticipantId { get; set; }
    public long? CoreParticipantInvestmentId { get; set; }
    public long? CoreParticipantId { get; set; }
    public string MvSourceOfFund { get; set; }
    public string SourceOfFundOther { get; set; }
    public string MvGrossIncome { get; set; }
    public string MvInvestmentPurpose { get; set; }
    public string InvestmentPurposeOther { get; set; }
    public decimal? Premium { get; set; }
    public string MvPremiumPaymentFreq { get; set; }
    public int? PensionAge { get; set; }
}
