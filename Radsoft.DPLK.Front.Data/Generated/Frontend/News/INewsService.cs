namespace Radsoft.DPLK.Front.App.Client.Services;

public interface INewsService
{
    Task<ObjectResponse<NewsResponse>> Get(Guid id);
    Task<ListResponse<NewsResponse>> List(ListRequest request);
    Task<StatusResponse> Add(NewsRequest request);
    Task<StatusResponse> Edit(Guid id, NewsRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

