using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.User.Query;

internal class GetUserVerificationGroupPicHandler : IRequestHandler<GetUserVerificationGroupPicRequest, ObjectResponse<GetUserVerificationGroupPicResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly ApplicationConfig _ApplicationConfig;


    public GetUserVerificationGroupPicHandler(
        ILogger<GetUserVerificationGroupPicHandler> logger,
        IMediator mediator,
        IHttpRequestHelper httpRequestHelper,
        IOptions<ApplicationConfig> applicationConfigOptions
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _HttpRequestHelper = httpRequestHelper;
        _ApplicationConfig = applicationConfigOptions.Value;
    }

    public async Task<ObjectResponse<GetUserVerificationGroupPicResponse>> Handle(GetUserVerificationGroupPicRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GetUserVerificationGroupPicResponse> result = new();
        try
        {
            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<ObjectResponse<GetUserVerificationGroupPicResponse>>(
                    httpMethod: HttpMethod.Post,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{_ApplicationConfig.Integration.Core.Endpoint.VerificationGroupPic}",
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
            _Logger.LogError(ex, "Failed Get User Verification Group Pic :: {request}", request);
            result.Error("Failed Get User Verification Group Pic", ex.Message);
        }
        return result;
    }
}
