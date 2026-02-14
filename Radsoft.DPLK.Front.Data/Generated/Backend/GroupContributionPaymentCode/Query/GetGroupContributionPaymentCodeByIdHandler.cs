using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupContributionPaymentCodeByIdRequest : IRequest<ObjectResponse<GroupContributionPaymentCodeResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupContributionPaymentCodeByIdHandler : IRequestHandler<GetGroupContributionPaymentCodeByIdRequest, ObjectResponse<GroupContributionPaymentCodeResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupContributionPaymentCodeByIdHandler(
        ILogger<GetGroupContributionPaymentCodeByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupContributionPaymentCodeResponse>> Handle(GetGroupContributionPaymentCodeByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupContributionPaymentCodeResponse> result = new ObjectResponse<GroupContributionPaymentCodeResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode>()
                .Where(d => d.GroupContributionPaymentCodeId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupContributionPaymentCodeResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupContributionPaymentCode {request}", request.Id);
            result.Error("Failed Get Detail GroupContributionPaymentCode", ex.Message);
        }
        return result;
    }
}

