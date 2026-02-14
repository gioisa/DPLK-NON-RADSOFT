namespace Radsoft.DPLK.Front.Core.Query;

internal class GetPortfolioInformasiFundInvestmentHandler : IRequestHandler<GetPortfolioInformasiFundInvestmentRequest, ListResponse<GetPortfolioInformasiFundInvestmentResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetPortfolioInformasiFundInvestmentHandler(
        ILogger<GetPortfolioInformasiFundInvestmentHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ListResponse<GetPortfolioInformasiFundInvestmentResponse>> Handle(GetPortfolioInformasiFundInvestmentRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GetPortfolioInformasiFundInvestmentResponse> result = new();
        try
        {
            var query = _Context.Entity<Data.Model.FundPosition>()
                .Where(a =>
                    a.Status == StatusApproval.Approved.ToString() &&
                    a.Date == _Context.Entity<Data.Model.FundPosition>()
                        .Where(b =>
                            b.CoreParticipantId == a.CoreParticipantId &&
                            b.ParticipantType == a.ParticipantType &&
                            b.CoreFundId == a.CoreFundId &&
                            b.CoreProductId == a.CoreProductId &&
                            b.Date <= request.Date.ToDateOnly() &&
                            b.Status == a.Status
                        )
                        .Max(b => b.Date)
                )
                .AsQueryable();

            if (request.CoreProductId.HasValue)
                query = query
                    .Where(a => a.CoreProductId == request.CoreProductId.Value)
                    .AsQueryable();

            if (request.ParticipantType == ParticipantType.Individu || (request.ParticipantType == ParticipantType.Group && !request.IsPic))
            {
                query = query
                    .Where(a =>
                        a.CoreParticipantId == request.Id &&
                        a.ParticipantType == request.ParticipantType.ToString()
                    )
                    .AsQueryable();
            }
            else if (request.ParticipantType == ParticipantType.Group && request.IsPic)
            {
                query = query
                    .Where(a =>
                        a.ParticipantType == request.ParticipantType.ToString() &&
                        _Context.Entity<Data.Model.GroupParticipantMember>().Any(b =>
                            b.CoreGroupParticipantId == request.Id &&
                            b.CoreGroupParticipantMemberId == a.CoreParticipantId &&
                            b.IsTerminated == false &&
                            b.Status == StatusApproval.Active.ToString()
                        )
                    )
                    .AsQueryable();
            }

            var data = await query
                    .GroupBy(a => new
                    {
                        a.CoreFundId,
                        a.Date,
                    })
                    .Select(a => new
                    {
                        a.Key.CoreFundId,
                        a.Key.Date,
                        MarketValue = a.Sum(b => b.MarketValue),
                        EmployerMarketValue = a.Sum(b => b.EmployerMarketValue),
                        Amount = a.Sum(b => b.Amount),
                        EmployerAmount = a.Sum(b => b.EmployerAmount),
                        Unit = a.Sum(b => b.Unit),
                        EmployerUnit = a.Sum(b => b.EmployerUnit),
                        Unrealized = a.Sum(b => b.Unrealized),
                        EmployerUnrealized = a.Sum(b => b.EmployerUnrealized)
                    })
                    .AsNoTracking()
                    .ToListAsync();

            var fundType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.FundType));
            var currency = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Currency));
            var riskAppetite = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.RiskAppetite));

            var fundIds = data.Select(a => a.CoreFundId).Distinct().ToList();
            var funds = await _Context.Entity<Data.Model.Fund>()
                .Where(a => fundIds.Contains(a.CoreFundId))
                .AsNoTracking()
                .ToListAsync();

            result.List = [];

            foreach (var item in data)
            {
                var fundObj = funds.Where(a => a.CoreFundId == item.CoreFundId).FirstOrDefault();

                var obj = new GetPortfolioInformasiFundInvestmentResponse
                {
                    Date = item.Date.Value,
                    Fund = fundObj?.Name,
                    FundType = fundType.ToReference(fundObj?.MvFundType),
                    Currency = currency.ToReference(fundObj?.MvCurrency),
                    RiskAppetie = riskAppetite.ToReference(fundObj?.MvRiskAppetite),
                    MarketValue = item.MarketValue ?? 0M,
                    EmployerMarketValue = item.EmployerMarketValue ?? 0M,
                    TotalMarketValue = ((item.MarketValue ?? 0M) + (item.EmployerMarketValue ?? 0M)),
                    Amount = item.Amount ?? 0M,
                    EmployerAmount = item.EmployerAmount ?? 0M,
                    TotalAmount = ((item.Amount ?? 0M) + (item.EmployerAmount ?? 0M)),
                    Unit = item.Unit ?? 0M,
                    EmployerUnit = item.EmployerUnit ?? 0M,
                    TotalUnit = ((item.Unit ?? 0M) + (item.EmployerUnit ?? 0M)),
                    Unrealized = item.Unrealized ?? 0M,
                    EmployerUnrealized = item.EmployerUnrealized ?? 0M,
                    TotalUnrealized = ((item.Unrealized ?? 0M) + (item.EmployerUnrealized ?? 0M))
                };

                result.List.Add(obj);
            }

            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Informasi Fund Investment");
            result.Error("Failed Get Informasi Fund Investment", ex.Message);
        }
        return result;
    }
}
