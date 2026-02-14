using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantInvestmentByIdRequest : IRequest<ObjectResponse<ParticipantInvestmentResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetParticipantInvestmentByIdHandler : IRequestHandler<GetParticipantInvestmentByIdRequest, ObjectResponse<ParticipantInvestmentResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantInvestmentByIdHandler(
        ILogger<GetParticipantInvestmentByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ParticipantInvestmentResponse>> Handle(GetParticipantInvestmentByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ParticipantInvestmentResponse> result = new ObjectResponse<ParticipantInvestmentResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment>()
                .Where(d => d.ParticipantInvestmentId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ParticipantInvestmentResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.ParticipantInvestment {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail ParticipantInvestment {request}", request.Id);
            result.Error("Failed Get Detail ParticipantInvestment", ex.Message);
        }
        return result;
    }
}

