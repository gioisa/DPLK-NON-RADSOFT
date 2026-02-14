using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class Actuarial : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid ActuarialId { get; set; }
    public long CoreActuarialId { get; set; }
    public string MvActuarialType { get; set; }
    public string MvActuarialParticipantType { get; set; }
    public int? Year { get; set; }
    public int? Month { get; set; }
    public decimal? Value { get; set; }
    public string Status { get; set; }
}
