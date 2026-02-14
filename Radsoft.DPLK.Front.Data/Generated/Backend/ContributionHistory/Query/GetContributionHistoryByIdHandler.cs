using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetContributionHistoryByIdRequest : IRequest<ObjectResponse<ContributionHistoryResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetContributionHistoryByIdHandler : IRequestHandler<GetContributionHistoryByIdRequest, ObjectResponse<ContributionHistoryResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetContributionHistoryByIdHandler(
        ILogger<GetContributionHistoryByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ContributionHistoryResponse>> Handle(GetContributionHistoryByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ContributionHistoryResponse> result = new ObjectResponse<ContributionHistoryResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ContributionHistory>()
                .Where(d => d.ContributionHistoryId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ContributionHistoryResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.ContributionHistory {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail ContributionHistory {request}", request.Id);
            result.Error("Failed Get Detail ContributionHistory", ex.Message);
        }
        return result;
    }
}

