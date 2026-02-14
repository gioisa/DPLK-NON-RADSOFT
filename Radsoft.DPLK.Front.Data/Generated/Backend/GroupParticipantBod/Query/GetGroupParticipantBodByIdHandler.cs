using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantBodByIdRequest : IRequest<ObjectResponse<GroupParticipantBodResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantBodByIdHandler : IRequestHandler<GetGroupParticipantBodByIdRequest, ObjectResponse<GroupParticipantBodResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantBodByIdHandler(
        ILogger<GetGroupParticipantBodByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantBodResponse>> Handle(GetGroupParticipantBodByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantBodResponse> result = new ObjectResponse<GroupParticipantBodResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantBod>()
                .Where(d => d.GroupParticipantBodId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupParticipantBodResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupParticipantBod {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipantBod {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipantBod", ex.Message);
        }
        return result;
    }
}

