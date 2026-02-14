namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncRepositoryResponse
{
    public Guid RepositoryId { get; set; }
    public string Modul { get; set; }
    public string FileName { get; set; }
    public string Description { get; set; }
    public string Extension { get; set; }
    public string MimeType { get; set; }
    public bool IsDeleted { get; set; }
    public byte[] Base64Compressed { get; set; }
}
