using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

internal class UpdateContributionHistoryGroupMemberHandler : IRequestHandler<UpdateContributionHistoryGroupMemberRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UpdateContributionHistoryGroupMemberHandler(
        ILogger<UpdateContributionHistoryGroupMemberHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UpdateContributionHistoryGroupMemberRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var sync = await _Mediator.Send(new GetSyncContributionGroupMemberRequest
            {
                GroupParticipantMemberId = request.Id
            });

            if (!sync.Succeeded)
            {
                result.BadRequest(sync.GetErrorMessage());
                return result;
            }

            if (sync.List != null && sync.List.Count > 0)
            {
                var contributionIds = sync.List.Select(a => a.GroupContributionMemberId).Distinct().ToList();
                var data = await _Context.Entity<Data.Model.ContributionHistory>()
                    .Where(a =>
                        a.CoreParticipantId == request.Id &&
                        a.ParticipantType == ParticipantType.Group.ToString() &&
                        contributionIds.Contains(a.CoreContributionId)
                    )
                    .ToListAsync();

                var edit = data
                    .Where(a => sync.List.Any(b => b.GroupContributionMemberId == a.CoreContributionId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.List.Where(a => a.GroupContributionMemberId == e.CoreContributionId).FirstOrDefault();

                    e.UpdatedAt = DateTime.Now;
                    e.UpdatedBy = request.UserAccountId.ToString();
                    e.Date = obj.Date;
                    e.CoreProductId = obj.ProductId;
                    e.MvContributionType = obj.MvContributionType;
                    e.EmployerGrossAmount = obj.EmployerGrossAmount;
                    e.GrossAmount = obj.GrossAmount;
                    e.RegistrationFee = obj.RegistrationFee;
                    e.MvContributionFeeType = obj.MvContributionFeeType;
                    e.ContributionFee = obj.ContributionFeeValue;
                    e.EmployerNetAmount = obj.EmployerNetAmount;
                    e.NetAmount = obj.NetAmount;
                    e.CoreCashRefId = obj.CashRefId;
                    e.BankInformation = obj.BankInformation;
                    e.Status = obj.Status;

                    _Context.Update(e);
                }

                var add = sync.List
                    .Where(a => !data.Any(b => b.CoreContributionId == a.GroupContributionMemberId))
                    .ToList();

                if (add.Count > 0)
                    _Context.Add(add.Select(a => new Data.Model.ContributionHistory
                    {
                        CreatedAt = DateTime.Now,
                        CreatedBy = request.UserAccountId.ToString(),
                        CoreContributionId = a.GroupContributionMemberId,
                        CoreParticipantId = a.GroupParticipantMemberId,
                        ParticipantType = ParticipantType.Group.ToString(),
                        Date = a.Date,
                        CoreProductId = a.ProductId,
                        MvContributionType = a.MvContributionType,
                        EmployerGrossAmount = a.EmployerGrossAmount,
                        GrossAmount = a.GrossAmount,
                        RegistrationFee = a.RegistrationFee,
                        MvContributionFeeType = a.MvContributionFeeType,
                        ContributionFee = a.ContributionFeeValue,
                        EmployerNetAmount = a.EmployerNetAmount,
                        NetAmount = a.NetAmount,
                        CoreCashRefId = a.CashRefId,
                        BankInformation = a.BankInformation,
                        Status = a.Status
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
            _Logger.LogError(ex, "Failed Update Contribution History Group Member");
            result.Error("Failed Update Contribution History Group Member", ex.Message);
        }
        return result;
    }
}
