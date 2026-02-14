using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class TaxSetting : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid TaxSettingId { get; set; }
    public long? CoreTaxSettingId { get; set; }
    public DateOnly? EffectiveDate { get; set; }
    public decimal? PphFinalRate { get; set; }
    public bool? IsContributionReturnFreeofTax { get; set; }
    public bool? IsDeathRetirementBenefitsFreeofTax { get; set; }
    public string Status { get; set; }
    public decimal? Ptkpfinal { get; set; }
}
