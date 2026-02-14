using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetMappingFundMemberItemByIdRequest : IRequest<ObjectResponse<MappingFundMemberItemResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetMappingFundMemberItemByIdHandler : IRequestHandler<GetMappingFundMemberItemByIdRequest, ObjectResponse<MappingFundMemberItemResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMappingFundMemberItemByIdHandler(
        ILogger<GetMappingFundMemberItemByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<MappingFundMemberItemResponse>> Handle(GetMappingFundMemberItemByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<MappingFundMemberItemResponse> result = new ObjectResponse<MappingFundMemberItemResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem>()
                .Where(d => d.MappingFundMemberItemId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<MappingFundMemberItemResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail MappingFundMemberItem {request}", request.Id);
            result.Error("Failed Get Detail MappingFundMemberItem", ex.Message);
        }
        return result;
    }
}

