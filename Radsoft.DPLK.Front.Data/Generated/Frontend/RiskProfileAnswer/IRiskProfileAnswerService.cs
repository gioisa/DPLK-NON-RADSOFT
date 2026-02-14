namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IRiskProfileAnswerService
{
    Task<ObjectResponse<RiskProfileAnswerResponse>> Get(long id);
    Task<ListResponse<RiskProfileAnswerResponse>> List(ListRequest request);
    Task<StatusResponse> Add(RiskProfileAnswerRequest request);
    Task<StatusResponse> Edit(long id, RiskProfileAnswerRequest request);
    Task<StatusResponse> Delete (long id);
    
}

