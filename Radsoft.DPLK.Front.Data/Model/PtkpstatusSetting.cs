using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class PtkpstatusSetting : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid PtkpstatusSettingId { get; set; }
    public long? CorePtkpstatusSettingId { get; set; }
    public long? CoreTaxSettingId { get; set; }
    public string StatusType { get; set; }
    public decimal? Nominal { get; set; }
    public string Description { get; set; }
    public bool? IsDeleted { get; set; }
}
