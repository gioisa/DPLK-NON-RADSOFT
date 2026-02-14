using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class RepositoryRequest
{
    [Required]
    public string Modul { get; set; }
    public FileModel File { get; set; }
    public FileByteModel FileByte { get; set; }
    [Required]
    public string Code { get; set; }
    public string Description { get; set; }
    public bool Replace { get; set; } = true;
    public Guid? ModulId { get; set; }
}

