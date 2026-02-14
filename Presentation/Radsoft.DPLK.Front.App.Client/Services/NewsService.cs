using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class NewsRequest
{
    [Required]
    public string Content { get; set; }
    public DateTime? ExpiredAt { get; set; }
    [Required]
    public string Title { get; set; }
}

public class NewsResponse
{
    public Guid Id { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? ExpiredAt { get; set; }
    public string Title { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public interface INewsService
{
    Task<ObjectResponse<NewsResponse>> Get(Guid id);
    Task<ListResponse<NewsResponse>> List(ListRequest request);
    Task<StatusResponse> Add(NewsRequest request);
    Task<StatusResponse> Edit(Guid id, NewsRequest request);
    Task<StatusResponse> Delete(Guid id);
}

public class NewsService : INewsService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public NewsService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<NewsResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<NewsResponse>>(HttpMethod.Get, $"/v1/News/get/{id}", null));
    }

    public async Task<ListResponse<NewsResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<NewsResponse>>(HttpMethod.Post, $"/v1/News/list", request));
    }

    public async Task<StatusResponse> Add(NewsRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/News/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, NewsRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/News/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/News/delete/{id}", null));
    }
}
