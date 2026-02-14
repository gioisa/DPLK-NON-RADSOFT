using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class PhDpsetting : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid PhDpsettingId { get; set; }
    public long? CorePhDpsettingId { get; set; }
    public long? CoreOrganizationId { get; set; }
    public string MvGrade { get; set; }
    public string MvPosition { get; set; }
    public decimal? BasicSalary { get; set; }
    public decimal? Phdp { get; set; }
    public string Status { get; set; }
}
