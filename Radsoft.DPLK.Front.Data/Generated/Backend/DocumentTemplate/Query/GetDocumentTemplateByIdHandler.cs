using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetDocumentTemplateByIdRequest : IRequest<ObjectResponse<DocumentTemplateResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetDocumentTemplateByIdHandler : IRequestHandler<GetDocumentTemplateByIdRequest, ObjectResponse<DocumentTemplateResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetDocumentTemplateByIdHandler(
        ILogger<GetDocumentTemplateByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<DocumentTemplateResponse>> Handle(GetDocumentTemplateByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<DocumentTemplateResponse> result = new ObjectResponse<DocumentTemplateResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.DocumentTemplate>()
                .Where(d => d.DocumentTemplateId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<DocumentTemplateResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.DocumentTemplate {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail DocumentTemplate {request}", request.Id);
            result.Error("Failed Get Detail DocumentTemplate", ex.Message);
        }
        return result;
    }
}

