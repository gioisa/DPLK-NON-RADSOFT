using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantAddressByIdRequest : IRequest<ObjectResponse<ParticipantAddressResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetParticipantAddressByIdHandler : IRequestHandler<GetParticipantAddressByIdRequest, ObjectResponse<ParticipantAddressResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantAddressByIdHandler(
        ILogger<GetParticipantAddressByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ParticipantAddressResponse>> Handle(GetParticipantAddressByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ParticipantAddressResponse> result = new ObjectResponse<ParticipantAddressResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantAddress>()
                .Where(d => d.ParticipantAddressId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ParticipantAddressResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.ParticipantAddress {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail ParticipantAddress {request}", request.Id);
            result.Error("Failed Get Detail ParticipantAddress", ex.Message);
        }
        return result;
    }
}

