using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;


namespace Radsoft.DPLK.Front.Core.User.Query;

public class GetUserVerificationGroupMemberHandler : IRequestHandler<GetUserVerificationGroupMemberRequest, ObjectResponse<GetUserVerificationGroupMemberResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;
    private readonly ApplicationConfig _ApplicationConfig;

    public GetUserVerificationGroupMemberHandler(
        ILogger<GetUserVerificationGroupMemberHandler> logger,
        IMediator mediator,
        IHttpRequestHelper httpRequestHelper,
        IUnitOfWork<ApplicationDBContext> context,
        IOptions<ApplicationConfig> applicationConfigOptions
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _HttpRequestHelper = httpRequestHelper;
        _Context = context;
        _ApplicationConfig = applicationConfigOptions.Value;
    }

    public async Task<ObjectResponse<GetUserVerificationGroupMemberResponse>> Handle(GetUserVerificationGroupMemberRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GetUserVerificationGroupMemberResponse> result = new();
        try
        {
            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<ObjectResponse<GetUserVerificationGroupMemberResponse>>(
                    httpMethod: HttpMethod.Post,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{_ApplicationConfig.Integration.Core.Endpoint.VerificationGroupMember}",
                    paramBody: request,
                    additionalHeaders: new Dictionary<string, string>
                    {
                        [_ApplicationConfig.Integration.Core.ApiTokenKeyName] = _ApplicationConfig.Integration.Core.ApiTokenKeyValue
                    }
                )
            );

            if (!httpRequestResponse.Succeeded && httpRequestResponse.Code == 500)
                throw new Exception(httpRequestResponse.Message, new Exception(httpRequestResponse.Description));
            else if (!httpRequestResponse.Succeeded && httpRequestResponse.Code != 500)
                return httpRequestResponse;

            #region Check Activation PIC
            var check = await _Context.Entity<Data.Model.MapUserAccountParticipant>()
                .Where(a =>
                    a.ParticipantId == httpRequestResponse.Data.ParticipantGroupId &&
                    a.ParticipantType == ParticipantType.Group.ToString() &&
                    a.IsPic == true
                )
                .AsNoTracking()
                .AnyAsync();

            if (!check)
            {
                result.BadRequest("PIC perusahaan anda belum melakukan aktifasi, mohon hubungi PIC perusahaan anda terlebih dahulu!");
                return result;
            }
            #endregion

            result = httpRequestResponse;
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get User Verification Group Member :: {request}", request);
            result.Error("Failed Get User Verification Group Member", ex.Message);
        }
        return result;
    }
}
