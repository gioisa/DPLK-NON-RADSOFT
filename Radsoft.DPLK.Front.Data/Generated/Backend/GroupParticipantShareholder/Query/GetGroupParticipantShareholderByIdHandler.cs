using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantShareholderByIdRequest : IRequest<ObjectResponse<GroupParticipantShareholderResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantShareholderByIdHandler : IRequestHandler<GetGroupParticipantShareholderByIdRequest, ObjectResponse<GroupParticipantShareholderResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantShareholderByIdHandler(
        ILogger<GetGroupParticipantShareholderByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantShareholderResponse>> Handle(GetGroupParticipantShareholderByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantShareholderResponse> result = new ObjectResponse<GroupParticipantShareholderResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantShareholder>()
                .Where(d => d.GroupParticipantShareholderId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupParticipantShareholderResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupParticipantShareholder {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipantShareholder {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipantShareholder", ex.Message);
        }
        return result;
    }
}

