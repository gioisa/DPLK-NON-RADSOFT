using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantChangeRequestByIdRequest : IRequest<ObjectResponse<ParticipantChangeRequestResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetParticipantChangeRequestByIdHandler : IRequestHandler<GetParticipantChangeRequestByIdRequest, ObjectResponse<ParticipantChangeRequestResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantChangeRequestByIdHandler(
        ILogger<GetParticipantChangeRequestByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ParticipantChangeRequestResponse>> Handle(GetParticipantChangeRequestByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ParticipantChangeRequestResponse> result = new ObjectResponse<ParticipantChangeRequestResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest>()
                .Where(d => d.ParticipantChangeRequestId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ParticipantChangeRequestResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail ParticipantChangeRequest {request}", request.Id);
            result.Error("Failed Get Detail ParticipantChangeRequest", ex.Message);
        }
        return result;
    }
}

