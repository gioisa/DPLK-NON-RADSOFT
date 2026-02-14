using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class Pph21ProgressiveRate : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid Pph21ProgressiveRateId { get; set; }
    public long? CorePph21ProgressiveRateId { get; set; }
    public long? CoreTaxSettingId { get; set; }
    public decimal? StartValue { get; set; }
    public decimal? EndValue { get; set; }
    public decimal? TaxRatePercent { get; set; }
    public bool? IsDeleted { get; set; }
}
