using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetMapUserAccountParticipantByIdRequest : IRequest<ObjectResponse<MapUserAccountParticipantResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetMapUserAccountParticipantByIdHandler : IRequestHandler<GetMapUserAccountParticipantByIdRequest, ObjectResponse<MapUserAccountParticipantResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMapUserAccountParticipantByIdHandler(
        ILogger<GetMapUserAccountParticipantByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<MapUserAccountParticipantResponse>> Handle(GetMapUserAccountParticipantByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<MapUserAccountParticipantResponse> result = new ObjectResponse<MapUserAccountParticipantResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.MapUserAccountParticipant>()
                .Where(d => d.MapUserAccountParticipantId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<MapUserAccountParticipantResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.MapUserAccountParticipant {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail MapUserAccountParticipant {request}", request.Id);
            result.Error("Failed Get Detail MapUserAccountParticipant", ex.Message);
        }
        return result;
    }
}

