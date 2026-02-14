using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantByIdRequest : IRequest<ObjectResponse<GroupParticipantResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantByIdHandler : IRequestHandler<GetGroupParticipantByIdRequest, ObjectResponse<GroupParticipantResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantByIdHandler(
        ILogger<GetGroupParticipantByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantResponse>> Handle(GetGroupParticipantByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantResponse> result = new ObjectResponse<GroupParticipantResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipant>()
                .Where(d => d.GroupParticipantId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupParticipantResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupParticipant {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipant {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipant", ex.Message);
        }
        return result;
    }
}

