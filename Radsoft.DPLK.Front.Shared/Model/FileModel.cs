using System.Buffers.Text;

namespace Radsoft.DPLK.Front.Shared.Model;

public class FileModel
{
    public int? No { get; set; } = null;
    public Guid? Id { get; set; } = null;
    public string Kode { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Filename { get; set; }
    public bool IsLoading { get; set; } = false;
    public bool IsUploaded { get; set; } = false;
    public bool IsMandatory { get; set; } = false;
    public string MimeType { get; set; }
    public string Base64 { get; set; }
    public List<string> AcceptTypes { get; set; }
    public long Size { get; set; } = 0;
    public List<FileModel> Items { get; set; } = [];

    public FileModel()
    {

    }

    public FileModel(string filename, string mimeType, string base64)
    {
        Filename = filename;
        MimeType = mimeType;
        Base64 = base64;
    }

    public string GetAcceptType()
    {
        return string.Join(", ", AcceptTypes);
    }
}

public class FileByteModel
{
    public byte[] File { get; set; }
    public string Filename { get; set; }
    public string MimeType { get; set; }

    public FileByteModel()
    {

    }

    public FileByteModel(string filename, string mimeType, byte[] file)
    {
        Filename = filename;
        MimeType = mimeType;
        File = file;
    }
}
