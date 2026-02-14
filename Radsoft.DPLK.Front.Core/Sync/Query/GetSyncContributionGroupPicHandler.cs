using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Query;

internal class GetSyncContributionGroupPicHandler : IRequestHandler<GetSyncContributionGroupPicRequest, ListResponse<GetSyncContributionGroupResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly ApplicationConfig _ApplicationConfig;

    public GetSyncContributionGroupPicHandler(
        ILogger<GetSyncContributionGroupPicHandler> logger,
        IMediator mediator,
        IHttpRequestHelper httpRequestHelper,
        IOptions<ApplicationConfig> applicationConfigOptions)
    {
        _Logger = logger;
        _Mediator = mediator;
        _HttpRequestHelper = httpRequestHelper;
        _ApplicationConfig = applicationConfigOptions.Value;
    }

    public async Task<ListResponse<GetSyncContributionGroupResponse>> Handle(GetSyncContributionGroupPicRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GetSyncContributionGroupResponse> result = new();
        try
        {
            var apiPath = _ApplicationConfig.Integration.Core.Endpoint.SyncContributionGroupPic.Replace("{groupParticipantId}", request.GroupParticipantId.ToString());
            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<ListResponse<GetSyncContributionGroupResponse>>(
                    httpMethod: HttpMethod.Get,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{apiPath}",
                    paramBody: null,
                    additionalHeaders: new Dictionary<string, string>
                    {
                        [_ApplicationConfig.Integration.Core.ApiTokenKeyName] = _ApplicationConfig.Integration.Core.ApiTokenKeyValue
                    }
                )
            );

            if (!httpRequestResponse.Succeeded && httpRequestResponse.Code == 500)
                throw new Exception(httpRequestResponse.Message, new Exception(httpRequestResponse.Description));

            result = httpRequestResponse;
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Sync Get Contribution Group Pic");
            result.Error("Failed Sync Get Contribution Group Pic", ex.Message);
        }
        return result;
    }
}
