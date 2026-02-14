using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class GroupParticipantInvestment : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid GroupParticipantInvestmentId { get; set; }
    public Guid GroupParticipantId { get; set; }
    public long? CoreGroupParticipantInvestmentId { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public string MvEmployerPremiumType { get; set; }
    public decimal? EmployerPremium { get; set; }
    public string MvPremiumType { get; set; }
    public decimal? Premium { get; set; }
    public string MvPremiumPaymentFreq { get; set; }
    public int? PensionAge { get; set; }
}
