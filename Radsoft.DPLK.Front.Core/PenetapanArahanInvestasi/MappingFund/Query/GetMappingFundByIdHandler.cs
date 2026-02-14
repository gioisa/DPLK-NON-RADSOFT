using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetMappingFundByIdRequest : IRequest<ObjectResponse<MappingFundResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetMappingFundByIdHandler : IRequestHandler<GetMappingFundByIdRequest, ObjectResponse<MappingFundResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMappingFundByIdHandler(
        ILogger<GetMappingFundByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<MappingFundResponse>> Handle(GetMappingFundByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<MappingFundResponse> result = new ObjectResponse<MappingFundResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.MappingFund>()
                .Where(d => d.MappingFundId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<MappingFundResponse>(item);

                if (item.ParticipantType == ParticipantType.Individu.ToString())
                {
                    result.Data.ParticipantName = await _Context.Entity<Data.Model.Participant>()
                        .Where(a => a.CoreParticipantId == item.CoreParticipantId)
                        .Select(a => a.Name)
                        .AsNoTracking()
                        .FirstOrDefaultAsync();
                }
                else if (item.ParticipantType == ParticipantType.Group.ToString())
                {
                    result.Data.ParticipantName = await _Context.Entity<Data.Model.GroupParticipant>()
                        .Where(a => a.CoreGroupParticipantId == item.CoreParticipantId)
                        .Select(a => a.Name)
                        .AsNoTracking()
                        .FirstOrDefaultAsync();
                }

                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.MappingFund {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail MappingFund {request}", request.Id);
            result.Error("Failed Get Detail MappingFund", ex.Message);
        }
        return result;
    }
}

