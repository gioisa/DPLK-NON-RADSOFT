using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class Repository : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid RepositoryId { get; set; }
    public string Code { get; set; }
    public Guid? ModulId { get; set; }
    public string Modul { get; set; }
    public string FileName { get; set; }
    public string Description { get; set; }
    public string Extension { get; set; }
    public string Base64 { get; set; }
    public string MimeType { get; set; }
}
