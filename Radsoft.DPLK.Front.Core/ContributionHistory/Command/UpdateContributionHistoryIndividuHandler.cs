
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

internal class UpdateContributionHistoryIndividuHandler : IRequestHandler<UpdateContributionHistoryIndividuRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UpdateContributionHistoryIndividuHandler(
        ILogger<UpdateContributionHistoryIndividuHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UpdateContributionHistoryIndividuRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var sync = await _Mediator.Send(new GetSyncContributionIndividuRequest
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
                var contributionIds = sync.List.Select(a => a.ContributionId).Distinct().ToList();
                var data = await _Context.Entity<Data.Model.ContributionHistory>()
                    .Where(a =>
                        a.CoreParticipantId == request.Id &&
                        a.ParticipantType == ParticipantType.Individu.ToString() &&
                        contributionIds.Contains(a.CoreContributionId)
                    )
                    .ToListAsync();

                var edit = data
                    .Where(a => sync.List.Any(b => b.ContributionId == a.CoreContributionId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.List.Where(a => a.ContributionId == e.CoreContributionId).FirstOrDefault();

                    e.UpdatedAt = DateTime.Now;
                    e.UpdatedBy = request.UserAccountId.ToString();
                    e.Date = obj.Date;
                    e.CoreProductId = obj.ProductId;
                    e.MvContributionType = obj.MvContributionType;
                    e.GrossAmount = obj.GrossAmount;
                    e.RegistrationFee = obj.RegistrationFee;
                    e.MvContributionFeeType = obj.MvContributionFeeType;
                    e.ContributionFee = obj.ContributionFeeValue;
                    e.NetAmount = obj.NetAmount;
                    e.CoreCashRefId = obj.CashRefId;
                    e.BankInformation = obj.BankInformation;
                    e.Status = obj.Status;

                    _Context.Update(e);
                }

                var add = sync.List
                    .Where(a => !data.Any(b => b.CoreContributionId == a.ContributionId))
                    .ToList();

                if (add.Count > 0)
                    _Context.Add(add.Select(a => new Data.Model.ContributionHistory
                    {
                        CreatedAt = DateTime.Now,
                        CreatedBy = request.UserAccountId.ToString(),
                        CoreContributionId = a.ContributionId,
                        CoreParticipantId = a.ParticipantId,
                        ParticipantType = ParticipantType.Individu.ToString(),
                        Date = a.Date,
                        CoreProductId = a.ProductId,
                        MvContributionType = a.MvContributionType,
                        GrossAmount = a.GrossAmount,
                        RegistrationFee = a.RegistrationFee,
                        MvContributionFeeType = a.MvContributionFeeType,
                        ContributionFee = a.ContributionFeeValue,
                        NetAmount = a.NetAmount,
                        CoreCashRefId = a.CashRefId,
                        BankInformation = a.BankInformation,
                        Status = a.Status,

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
            _Logger.LogError(ex, "Failed Update Contribution History Individu");
            result.Error("Failed Update Contribution History Individu", ex.Message);
        }
        return result;
    }
}
