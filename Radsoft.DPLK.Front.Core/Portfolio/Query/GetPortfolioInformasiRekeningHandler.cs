namespace Radsoft.DPLK.Front.Core.Query;

public class ContributionHistoryGroupModel
{
    public string Key { get; set; }
    public decimal? NetAmount { get; set; }
    public decimal? EmployerNetAmount { get; set; }
}

internal class GetPortfolioInformasiRekeningHandler : IRequestHandler<GetPortfolioInformasiRekeningRequest, ListResponse<GetPortfolioInformasiRekeningResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetPortfolioInformasiRekeningHandler(
        ILogger<GetPortfolioInformasiRekeningHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ListResponse<GetPortfolioInformasiRekeningResponse>> Handle(GetPortfolioInformasiRekeningRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GetPortfolioInformasiRekeningResponse> result = new();
        try
        {
            var query = _Context.Entity<Data.Model.ContributionHistory>()
                .Where(a =>
                    a.Status == StatusApproval.Approved.ToString() &&
                    a.Date <= request.Date.ToDateOnly()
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
                .GroupBy(a => a.MvContributionType)
                .Select(a => new ContributionHistoryGroupModel
                {
                    Key = a.Key,
                    NetAmount = a.Sum(x => x.NetAmount),
                    EmployerNetAmount = a.Sum(x => x.EmployerNetAmount)
                })
                .AsNoTracking()
                .ToListAsync();

            var contributionType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.ContributionType));

            result.List = [];

            var iuranAwal = data
                .Where(a => a.Key == "1")
                .FirstOrDefault();
            iuranAwal.Key = "2";

            data = [.. data
                .GroupBy(a => a.Key)
                .Select(a => new ContributionHistoryGroupModel
                {
                    Key = a.Key,
                    NetAmount = a.Sum(x => x.NetAmount),
                    EmployerNetAmount = a.Sum(x => x.EmployerNetAmount)
                })];

            foreach (var item in data)
            {
                var netAmount = item.NetAmount ?? 0M;
                var employerNetAmount = item.EmployerNetAmount ?? 0M;

                var obj = new GetPortfolioInformasiRekeningResponse
                {
                    ContributionType = contributionType.ToReference(item.Key),
                    NetAmount = netAmount,
                    EmployerNetAmount = employerNetAmount,
                    Total = (netAmount + employerNetAmount)
                };

                result.List.Add(obj);
            }

            result.List = [.. result.List.OrderBy(a => a.ContributionType.Code)];
            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Informasi Rekening");
            result.Error("Failed Get Informasi Rekening", ex.Message);
        }
        return result;
    }
}
