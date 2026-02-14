using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class SubmitToCoreGroupContributionRequest : IRequest<StatusResponse>
{
    public Guid GroupContributionId { get; set; }
}
#endregion

internal class SubmitToCoreGroupContributionHandler : IRequestHandler<SubmitToCoreGroupContributionRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;
    private readonly ApplicationConfig _ApplicationConfig;

    public SubmitToCoreGroupContributionHandler(
        ILogger<SubmitToCoreGroupContributionHandler> logger,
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

    public async Task<StatusResponse> Handle(SubmitToCoreGroupContributionRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var req = await _Context.Entity<Data.Model.GroupContribution>()
                .Where(a => a.GroupContributionId == request.GroupContributionId)
                .Include(a => a.GroupParticipant)
                .Include(a => a.GroupContributionMember)
                    .ThenInclude(a => a.GroupParticipantMember)
                .Include(a => a.GroupContributionPaymentCode)
                .Select(a => new
                {
                    GroupContributionId = a.GroupContributionId,
                    GroupParticipantId = a.GroupParticipant.CoreGroupParticipantId,
                    ContributionDate = a.ContributionDate,
                    PaymentDate = a.PaymentDate,
                    ProductId = a.CoreProductId,
                    ContributionTypeCode = a.MvContributionType,
                    ContributionFeeTypeCode = a.MvContributionFeeType,
                    CashRefId = a.CoreCashRefId,
                    BankInformation = _Context.Entity<Data.Model.CashRef>()
                        .Where(b => b.CoreCashRefId == a.CoreCashRefId)
                        .Select(a => a.Name)
                        .FirstOrDefault(),
                    TotalEmployerGrossAmount = a.TotalEmployerGrossAmount,
                    TotalGrossAmount = a.TotalGrossAmount,
                    TotalContributionFeeValue = a.TotalContributionFeeValue,
                    TotalRegistrationFee = a.TotalRegistrationFee,
                    TotalEmployerNetAmount = a.TotalEmployerNetAmount,
                    TotalNetAmount = a.TotalNetAmount,
                    PaymentCode = a.GroupContributionPaymentCode.PaymentCode,
                    Members = a.GroupContributionMember.Select(b => new
                    {
                        GroupContributionMemberId = b.GroupContributionMemberId,
                        GroupParticipantMemberId = b.GroupParticipantMember.CoreGroupParticipantMemberId,
                        EmployerGrossAmount = b.EmployerGrossAmount,
                        GrossAmount = b.GrossAmount,
                        ContributionFeeValue = b.ContributionFeeValue,
                        RegistrationFee = b.RegistrationFee,
                        EmployerNetAmount = b.EmployerNetAmount,
                        NetAmount = b.NetAmount
                    }).ToList()
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<StatusResponse>(
                    httpMethod: HttpMethod.Post,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{_ApplicationConfig.Integration.Core.Endpoint.GroupContributionSubmit}",
                    paramBody: req,
                    additionalHeaders: new Dictionary<string, string>
                    {
                        [_ApplicationConfig.Integration.Core.ApiTokenKeyName] = _ApplicationConfig.Integration.Core.ApiTokenKeyValue
                    }
                )
            );

            if (httpRequestResponse.Succeeded)
                result.OK();
            else
            {
                _Logger.LogError(new Exception(httpRequestResponse.GetErrorMessage()), "Something went wrong while request at Submit to Core Group Contribution");
                result.Error("Something went wrong while request at Submit to Core Group Contribution", httpRequestResponse.GetErrorMessage());
            }
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Submit to Core Group Contribution");
            result.Error("Failed Submit to Core Group Contribution", ex.Message);
        }
        return result;
    }
}
