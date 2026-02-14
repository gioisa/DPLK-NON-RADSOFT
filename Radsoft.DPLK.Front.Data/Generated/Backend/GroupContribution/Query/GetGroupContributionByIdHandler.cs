using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupContributionByIdRequest : IRequest<ObjectResponse<GroupContributionResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupContributionByIdHandler : IRequestHandler<GetGroupContributionByIdRequest, ObjectResponse<GroupContributionResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupContributionByIdHandler(
        ILogger<GetGroupContributionByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupContributionResponse>> Handle(GetGroupContributionByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupContributionResponse> result = new ObjectResponse<GroupContributionResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupContribution>()
                .Where(d => d.GroupContributionId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupContributionResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupContribution {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupContribution {request}", request.Id);
            result.Error("Failed Get Detail GroupContribution", ex.Message);
        }
        return result;
    }
}

