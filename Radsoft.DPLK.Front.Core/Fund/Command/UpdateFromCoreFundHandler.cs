namespace Radsoft.DPLK.Front.Core.Command;

internal class UpdateFromCoreFundHandler : IRequestHandler<UpdateFromCoreFundRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UpdateFromCoreFundHandler(
        ILogger<UpdateFromCoreFundHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UpdateFromCoreFundRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var sync = await _Mediator.Send(new GetSyncFundRequest());
            if (!sync.Succeeded)
            {
                result.BadRequest(sync.GetErrorMessage());
                return result;
            }

            if (sync.List is not null && sync.List.Count > 0)
            {
                var fundIds = sync.List
                    .Select(a => a.FundId)
                    .Distinct()
                    .ToList();

                var data = await _Context.Entity<Data.Model.Fund>()
                    .Where(a => fundIds.Contains(a.CoreFundId))
                    .ToListAsync();

                var edit = data
                    .Where(a => sync.List.Any(b => b.FundId == a.CoreFundId))
                    .ToList();

                foreach (var e in edit)
                {
                    var obj = sync.List
                        .Where(a => a.FundId == e.CoreFundId)
                        .FirstOrDefault();

                    e.UpdatedAt = DateTime.Now;
                    e.UpdatedBy = "System Sync";
                    e.FundCode = obj.FundCode;
                    e.Name = obj.Name;
                    e.Description = obj.Description;
                    e.MvFundType = obj.MvFundType;
                    e.MvCurrency = obj.MvCurrency;
                    e.MvRiskAppetite = obj.MvRiskAppetite;
                    e.DueDate = obj.DueDate;
                    e.Status = obj.Status;

                    _Context.Update(e);
                }

                var add = sync.List
                    .Where(a => !data.Any(b => b.CoreFundId == a.FundId))
                    .ToList();

                if (add.Count > 0)
                    _Context.Add(add.Select(a => new Data.Model.Fund
                    {
                        CreatedAt = DateTime.Now,
                        CreatedBy = "System Sync",
                        CoreFundId = a.FundId,
                        FundCode = a.FundCode,
                        Name = a.Name,
                        Description = a.Description,
                        MvFundType = a.MvFundType,
                        MvCurrency = a.MvCurrency,
                        MvRiskAppetite = a.MvRiskAppetite,
                        DueDate = a.DueDate,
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
            _Logger.LogError(ex, "Failed Update Fund from Core");
            result.Error("Failed Update Fund from Core", ex.Message);
        }
        return result;
    }
}
