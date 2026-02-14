using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetOrganizationByIdRequest : IRequest<ObjectResponse<OrganizationResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetOrganizationByIdHandler : IRequestHandler<GetOrganizationByIdRequest, ObjectResponse<OrganizationResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetOrganizationByIdHandler(
        ILogger<GetOrganizationByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<OrganizationResponse>> Handle(GetOrganizationByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<OrganizationResponse> result = new ObjectResponse<OrganizationResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Organization>()
                .Where(d => d.OrganizationId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<OrganizationResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.Organization {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Organization {request}", request.Id);
            result.Error("Failed Get Detail Organization", ex.Message);
        }
        return result;
    }
}

