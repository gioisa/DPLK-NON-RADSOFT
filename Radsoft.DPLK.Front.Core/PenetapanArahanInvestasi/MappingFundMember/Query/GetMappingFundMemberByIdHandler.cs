using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetMappingFundMemberByIdRequest : IRequest<ObjectResponse<MappingFundMemberResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetMappingFundMemberByIdHandler : IRequestHandler<GetMappingFundMemberByIdRequest, ObjectResponse<MappingFundMemberResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMappingFundMemberByIdHandler(
        ILogger<GetMappingFundMemberByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<MappingFundMemberResponse>> Handle(GetMappingFundMemberByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<MappingFundMemberResponse> result = new ObjectResponse<MappingFundMemberResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.MappingFundMember>()
                .Where(d => d.MappingFundMemberId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<MappingFundMemberResponse>(item);
                result.Data.GroupParticipantMemberName = await _Context.Entity<Data.Model.GroupParticipantMember>()
                    .Where(a => a.CoreGroupParticipantMemberId == item.CoreGroupParticipantMemberId)
                    .Select(a => a.Name)
                    .FirstOrDefaultAsync();
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.MappingFundMember {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail MappingFundMember {request}", request.Id);
            result.Error("Failed Get Detail MappingFundMember", ex.Message);
        }
        return result;
    }
}

