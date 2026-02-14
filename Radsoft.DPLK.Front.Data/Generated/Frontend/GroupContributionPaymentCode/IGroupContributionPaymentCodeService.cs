namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IGroupContributionPaymentCodeService
{
    Task<ObjectResponse<GroupContributionPaymentCodeResponse>> Get(Guid id);
    Task<ListResponse<GroupContributionPaymentCodeResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupContributionPaymentCodeRequest request);
    Task<StatusResponse> Edit(Guid id, GroupContributionPaymentCodeRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

