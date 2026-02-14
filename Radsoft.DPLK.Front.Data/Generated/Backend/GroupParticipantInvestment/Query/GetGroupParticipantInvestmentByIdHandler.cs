using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantInvestmentByIdRequest : IRequest<ObjectResponse<GroupParticipantInvestmentResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantInvestmentByIdHandler : IRequestHandler<GetGroupParticipantInvestmentByIdRequest, ObjectResponse<GroupParticipantInvestmentResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantInvestmentByIdHandler(
        ILogger<GetGroupParticipantInvestmentByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantInvestmentResponse>> Handle(GetGroupParticipantInvestmentByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantInvestmentResponse> result = new ObjectResponse<GroupParticipantInvestmentResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment>()
                .Where(d => d.GroupParticipantInvestmentId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupParticipantInvestmentResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipantInvestment {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipantInvestment", ex.Message);
        }
        return result;
    }
}

