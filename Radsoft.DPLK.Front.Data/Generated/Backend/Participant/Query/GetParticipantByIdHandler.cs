using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantByIdRequest : IRequest<ObjectResponse<ParticipantResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetParticipantByIdHandler : IRequestHandler<GetParticipantByIdRequest, ObjectResponse<ParticipantResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantByIdHandler(
        ILogger<GetParticipantByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ParticipantResponse>> Handle(GetParticipantByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ParticipantResponse> result = new ObjectResponse<ParticipantResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Participant>()
                .Where(d => d.ParticipantId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ParticipantResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.Participant {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Participant {request}", request.Id);
            result.Error("Failed Get Detail Participant", ex.Message);
        }
        return result;
    }
}

