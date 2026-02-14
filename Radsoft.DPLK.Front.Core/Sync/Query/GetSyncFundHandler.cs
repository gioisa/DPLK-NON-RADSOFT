using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Query;

internal class GetSyncFundHandler : IRequestHandler<GetSyncFundRequest, ListResponse<GetSyncFundResponse>>
{
    private readonly ILogger _Logger;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly ApplicationConfig _ApplicationConfig;

    public GetSyncFundHandler(
        ILogger<GetSyncFundHandler> logger,
        IHttpRequestHelper httpRequestHelper,
        IOptions<ApplicationConfig> applicationConfigOptions)
    {
        _Logger = logger;
        _HttpRequestHelper = httpRequestHelper;
        _ApplicationConfig = applicationConfigOptions.Value;
    }

    public async Task<ListResponse<GetSyncFundResponse>> Handle(GetSyncFundRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GetSyncFundResponse> result = new();
        try
        {
            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<ListResponse<GetSyncFundResponse>>(
                    httpMethod: HttpMethod.Get,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{_ApplicationConfig.Integration.Core.Endpoint.SyncFund}",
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
            _Logger.LogError(ex, "Failed Sync Get Fund");
            result.Error("Failed Sync Get Fund", ex.Message);
        }
        return result;
    }
}
