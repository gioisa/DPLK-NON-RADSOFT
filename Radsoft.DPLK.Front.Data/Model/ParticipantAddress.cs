using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class ParticipantAddress : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid ParticipantAddressId { get; set; }
    public Guid ParticipantId { get; set; }
    public long? CoreParticipantAddressId { get; set; }
    public long? CoreParticipantId { get; set; }
    public string MvAddressType { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string AddressLine3 { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public string MvUrbanVillage { get; set; }
    public string MvDistrict { get; set; }
    public string MvMunicipal { get; set; }
    public string MvProvince { get; set; }
    public string ZipCode { get; set; }
    public string Phone { get; set; }
}
