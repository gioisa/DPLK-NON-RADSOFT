namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IProductService
{
    Task<ObjectResponse<ProductResponse>> Get(Guid id);
    Task<ListResponse<ProductResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ProductRequest request);
    Task<StatusResponse> Edit(Guid id, ProductRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

