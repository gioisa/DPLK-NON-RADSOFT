
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

internal class UpdateFundPositionIndividuHandler : IRequestHandler<UpdateFundPositionIndividuRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UpdateFundPositionIndividuHandler(
        ILogger<UpdateFundPositionIndividuHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UpdateFundPositionIndividuRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var sync = await _Mediator.Send(new GetSyncFundPositionIndividuRequest
            {
                ParticipantId = request.Id
            });

            if (!sync.Succeeded)
            {
                result.BadRequest(sync.GetErrorMessage());
                return result;
            }

            if (sync.List != null && sync.List.Count > 0)
            {
                var fundPositionIds = sync.List.Select(a => a.FundPositionId).Distinct().ToList();
                var data = await _Context.Entity<Data.Model.FundPosition>()
                    .Where(a =>
                        a.CoreParticipantId == request.Id &&
                        a.ParticipantType == ParticipantType.Individu.ToString() &&
                        fundPositionIds.Contains(a.CoreFundPositionId)
                    )
                    .ToListAsync();

                var edit = data
                    .Where(a => sync.List.Any(b => b.FundPositionId == a.CoreFundPositionId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.List.Where(a => a.FundPositionId == e.CoreFundPositionId).FirstOrDefault();

                    e.UpdatedAt = DateTime.Now;
                    e.UpdatedBy = request.UserAccountId.ToString();
                    e.CoreEndDayTrailsId = obj.EndDayTrailsId;
                    e.Date = obj.Date;
                    e.CoreProductId = obj.ProductId;
                    e.CoreFundId = obj.FundId;
                    e.AvgPrice = obj.AvgPrice;
                    e.Nav = obj.Nav;
                    e.EmployerUnit = obj.EmployerUnit;
                    e.Unit = obj.Unit;
                    e.EmployerAmount = obj.EmployerAmount;
                    e.Amount = obj.Amount;
                    e.EmployerMarketValue = obj.EmployerMarketValue;
                    e.MarketValue = obj.MarketValue;
                    e.EmployerUnrealized = obj.EmployerUnrealized;
                    e.Unrealized = obj.Unrealized;
                    e.Status = obj.Status;
                    e.SourceOfFundType = obj.SourceOfFundType;

                    _Context.Update(e);
                }

                var add = sync.List
                    .Where(a => !data.Any(b => b.CoreFundPositionId == a.FundPositionId))
                    .ToList();

                if (add.Count > 0)
                    _Context.Add(add.Select(a => new Data.Model.FundPosition
                    {
                        CreatedAt = DateTime.Now,
                        CreatedBy = request.UserAccountId.ToString(),
                        CoreFundPositionId = a.FundPositionId,
                        CoreEndDayTrailsId = a.EndDayTrailsId,
                        Date = a.Date,
                        ParticipantType = a.ParticipantType,
                        CoreParticipantId = a.ParticipantId,
                        CoreProductId = a.ProductId,
                        CoreFundId = a.FundId,
                        AvgPrice = a.AvgPrice,
                        Nav = a.Nav,
                        EmployerUnit = a.EmployerUnit,
                        Unit = a.Unit,
                        EmployerAmount = a.EmployerAmount,
                        Amount = a.Amount,
                        EmployerMarketValue = a.EmployerMarketValue,
                        MarketValue = a.MarketValue,
                        EmployerUnrealized = a.EmployerUnrealized,
                        Unrealized = a.Unrealized,
                        Status = a.Status,
                        SourceOfFundType = a.SourceOfFundType
                    }).ToList());

                var commit = await _Context.Commit();
                if (!commit.Success)
                {
                    _Logger.LogError(commit.ex, "Something went wrong while commit");
                    result.Error("Something went wrong while commit", commit.Message);
                    return result;
                }
            }

            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Update Fund Position Individu");
            result.Error("Failed Update Fund Position Individu", ex.Message);
        }
        return result;
    }
}
