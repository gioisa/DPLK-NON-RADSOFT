using Radsoft.DPLK.Front.Data.Model;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetAccumulatedContributionsRequest : IRequest<ObjectResponse<GetAccumulatedContributionsResponse>>
{
    public DateOnly TransactionDate { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public long CoreParticipantId { get; set; }
    public long CoreProductId { get; set; }
    public string BeneficaryType { get; set; }
}

internal class GetAccumulatedContributionsHandler : IRequestHandler<GetAccumulatedContributionsRequest, ObjectResponse<GetAccumulatedContributionsResponse>>
{
    private readonly ILogger _logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _context;

    public GetAccumulatedContributionsHandler(
        ILogger<GetAccumulatedContributionsHandler> logger,
        IMapper mapper,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _context = context;
    }

    public async Task<ObjectResponse<GetAccumulatedContributionsResponse>> Handle(GetAccumulatedContributionsRequest request, CancellationToken cancellationToken)
    {
        var result = new ObjectResponse<GetAccumulatedContributionsResponse>();
        result.Data = new GetAccumulatedContributionsResponse();
        try
        {

            var maxDateFundposition =
                        from fp in _context.Entity<FundPosition>().AsNoTracking()
                        where fp.CoreParticipantId == request.CoreParticipantId
                              && fp.ParticipantType == request.ParticipantType.ToString()
                              && fp.CoreProductId == request.CoreProductId
                              && fp.Date <= request.TransactionDate
                              && fp.Status == StatusApproval.Approved.ToString()
                        group fp by new { fp.CoreParticipantId, fp.ParticipantType, fp.CoreProductId } into g
                        select new
                        {
                            g.Key.CoreParticipantId,
                            g.Key.ParticipantType,
                            g.Key.CoreProductId,
                            MaxDate = g.Max(x => x.Date)
                        };

            var fundPosition = (from fp in _context.Entity<FundPosition>().AsNoTracking()
                                join ld in maxDateFundposition
                                on new { fp.CoreParticipantId, fp.ParticipantType, fp.CoreProductId, fp.Date }
                                equals new { ld.CoreParticipantId, ld.ParticipantType, ld.CoreProductId, Date = ld.MaxDate }
                                where fp.Status == StatusApproval.Approved.ToString()
                                select fp).ToList();

            if (request.ParticipantType == ParticipantType.Individu)
            {
                var contribution = _context.Entity<ContributionHistory>()
                                           .Where(p => p.CoreParticipantId == request.CoreParticipantId &&
                                                      p.Date <= request.TransactionDate &&
                                                      p.CoreProductId == request.CoreProductId &&
                                                      p.Status == StatusApproval.Approved.ToString())
                                           .AsNoTracking()
                                           .ToList();

                result.Data.ParticipantContribution = contribution.Where(p => p.MvContributionType == "1" || p.MvContributionType == "2").Any() ? contribution.Where(p => p.MvContributionType == "1" || p.MvContributionType == "2").Sum(p => p.NetAmount) : 0M;
                result.Data.EmployerContribution = 0M;
                result.Data.VoluntaryContribution = contribution.Where(p => p.MvContributionType == "3").Any() ? contribution.Where(p => p.MvContributionType == "3").Sum(p => p.NetAmount) : 0M;
                result.Data.InvestmentReturn = fundPosition.Any() ? fundPosition.Sum(p => p.Unrealized) : 0;
                result.Data.PensionBenefit = fundPosition.Any() ? fundPosition.Sum(p => p.MarketValue) : 0;
            }
            else
            {
                var gContribution = _context.Entity<GroupContributionMember>()
                                          .Include(p => p.GroupContribution)
                                          .Include(p => p.GroupParticipantMember)
                                          .Where(p => p.GroupParticipantMember.CoreGroupParticipantMemberId == request.CoreParticipantId &&
                                                      p.GroupContribution.ContributionDate <= request.TransactionDate &&
                                                      p.GroupContribution.CoreProductId == request.CoreProductId &&
                                                      p.GroupContribution.Status == StatusApproval.Approved.ToString())
                                          .AsNoTracking()
                                          .ToList();

                result.Data.ParticipantContribution = gContribution.Where(p => p.GroupContribution.MvContributionType == "1" || p.GroupContribution.MvContributionType == "2").Any() ? gContribution.Where(p => p.GroupContribution.MvContributionType == "1" || p.GroupContribution.MvContributionType == "2").Sum(p => p.NetAmount) : 0M;
                result.Data.EmployerContribution = gContribution.Where(p => p.GroupContribution.MvContributionType == "1" || p.GroupContribution.MvContributionType == "2").Any() ? gContribution.Where(p => p.GroupContribution.MvContributionType == "1" || p.GroupContribution.MvContributionType == "2").Sum(p => p.EmployerNetAmount) : 0M;
                result.Data.VoluntaryContribution = gContribution.Where(p => p.GroupContribution.MvContributionType == "3").Any() ? gContribution.Where(p => p.GroupContribution.MvContributionType == "3").Sum(p => p.NetAmount) : 0M;

                result.Data.InvestmentReturn = fundPosition.Any() ? fundPosition.Sum(p => p.Unrealized + p.EmployerUnrealized) : 0;
                if (request.BeneficaryType == "7")
                {

                    result.Data.PensionBenefit = fundPosition.Any() ? fundPosition.Sum(p => p.MarketValue) : 0;
                }
                else
                {
                    result.Data.PensionBenefit = fundPosition.Any() ? fundPosition.Sum(p => p.MarketValue + p.EmployerMarketValue) : 0;
                }
            }

            result.OK();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed Get Detail Accumulated Contributions");
            result.Error("Failed Get Detail Accumulated Contributions", ex.Message);
        }
        return result;
    }
}

