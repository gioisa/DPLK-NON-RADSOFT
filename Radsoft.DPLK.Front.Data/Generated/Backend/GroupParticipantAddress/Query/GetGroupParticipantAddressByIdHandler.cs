using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantAddressByIdRequest : IRequest<ObjectResponse<GroupParticipantAddressResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantAddressByIdHandler : IRequestHandler<GetGroupParticipantAddressByIdRequest, ObjectResponse<GroupParticipantAddressResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantAddressByIdHandler(
        ILogger<GetGroupParticipantAddressByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantAddressResponse>> Handle(GetGroupParticipantAddressByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantAddressResponse> result = new ObjectResponse<GroupParticipantAddressResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantAddress>()
                .Where(d => d.GroupParticipantAddressId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupParticipantAddressResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupParticipantAddress {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipantAddress {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipantAddress", ex.Message);
        }
        return result;
    }
}

