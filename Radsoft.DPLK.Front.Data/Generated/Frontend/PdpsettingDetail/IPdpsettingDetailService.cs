namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IPdpsettingDetailService
{
    Task<ObjectResponse<PdpsettingDetailResponse>> Get(Guid id);
    Task<ListResponse<PdpsettingDetailResponse>> List(ListRequest request);
    Task<StatusResponse> Add(PdpsettingDetailRequest request);
    Task<StatusResponse> Edit(Guid id, PdpsettingDetailRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

