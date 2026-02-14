
using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Query;

internal class GetSyncRepositoryHandler : IRequestHandler<GetSyncRepositoryRequest, ListResponse<GetSyncRepositoryResponse>>
{
    private readonly ILogger _Logger;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly ApplicationConfig _ApplicationConfig;

    public GetSyncRepositoryHandler(
        ILogger<GetSyncRepositoryHandler> logger,
        IHttpRequestHelper httpRequestHelper,
        IOptions<ApplicationConfig> applicationConfigOptions
        )
    {
        _Logger = logger;
        _HttpRequestHelper = httpRequestHelper;
        _ApplicationConfig = applicationConfigOptions.Value;
    }

    public async Task<ListResponse<GetSyncRepositoryResponse>> Handle(GetSyncRepositoryRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GetSyncRepositoryResponse> result = new();
        try
        {
            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<ListResponse<GetSyncRepositoryResponse>>(
                    httpMethod: HttpMethod.Post,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{_ApplicationConfig.Integration.Core.Endpoint.SyncRepository}",
                    paramBody: request,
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
            _Logger.LogError(ex, $"Failed Sync Get Repository {request.ParticipantType}");
            result.Error($"Failed Sync Get Repository {request.ParticipantType}", ex.Message);
        }
        return result;
    }
}
