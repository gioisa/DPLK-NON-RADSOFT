namespace Radsoft.DPLK.Front.App.Client.Services;

public class FileObject
{
    public string Filename { get; set; }
    public string MimeType { get; set; }
    public string Base64 { get; set; }

    public FileObject()
    {

    }

    public FileObject(string filename, string mimeType, string base64)
    {
        Filename = filename;
        MimeType = mimeType;
        Base64 = base64;
    }
}

public class RepositoryRequest
{   
    public string Modul { get; set; }
    public FileModel File { get; set; }
    public FileByteModel FileByte { get; set; }
    public string Code { get; set; }
    public string Description { get; set; }
    public bool Replace { get; set; } = true;
    public Guid? ModulId { get; set; }
}

public class RepositoryResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string Description { get; set; }
    public string Extension { get; set; }
    public string FileName { get; set; }
    public string MimeType { get; set; }
    public string Modul { get; set; }
    public Guid? ModulId { get; set; }
}

public interface IRepositoryService
{
    Task<ObjectResponse<FileModel>> Get(Guid id);
    Task<ObjectResponse<FileByteModel>> GetByte(Guid id);
    Task<ListResponse<RepositoryResponse>> List(ListRequest request);
    Task<ObjectResponse<Guid>> Upload(RepositoryRequest request);
    Task<StatusResponse> Delete(Guid id);
}

public class RepositoryService : IRepositoryService
{
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public RepositoryService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }

    public async Task<ObjectResponse<FileModel>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<FileModel>>(HttpMethod.Get, $"/v1/Repository/get/{id}", null));
    }

    public async Task<ObjectResponse<FileByteModel>> GetByte(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<FileByteModel>>(HttpMethod.Get, $"/v1/Repository/get_byte/{id}", null));
    }

    public async Task<ListResponse<RepositoryResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<RepositoryResponse>>(HttpMethod.Post, $"/v1/Repository/list", request));
    }

    public async Task<ObjectResponse<Guid>> Upload(RepositoryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<Guid>>(HttpMethod.Post, $"/v1/Repository/upload", request));
    }

    public async Task<StatusResponse> Delete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/Repository/delete/{id}", null));
    }
}
