using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class Organization : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid OrganizationId { get; set; }
    public long CoreOrganizationId { get; set; }
    public string MvOrganizationType { get; set; }
    public string OrganizationName { get; set; }
    public int Level { get; set; }
    public DateOnly? EstDate { get; set; }
    public string EstDeedNo { get; set; }
    public long? CoreOrganizationParentId { get; set; }
    public string LicenseNo { get; set; }
    public string NotaryName { get; set; }
    public string MvCompanyAsset { get; set; }
    public string MvTypeOfEntity { get; set; }
    public string TypeOfEntityOther { get; set; }
    public string Status { get; set; }
    public string Email { get; set; }
}
