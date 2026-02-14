using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetDocumentPaymentByIdRequest : IRequest<ObjectResponse<DocumentPaymentResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetDocumentPaymentByIdHandler : IRequestHandler<GetDocumentPaymentByIdRequest, ObjectResponse<DocumentPaymentResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetDocumentPaymentByIdHandler(
        ILogger<GetDocumentPaymentByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<DocumentPaymentResponse>> Handle(GetDocumentPaymentByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<DocumentPaymentResponse> result = new ObjectResponse<DocumentPaymentResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.DocumentPayment>()
                .Where(d => d.DocumentPaymentId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<DocumentPaymentResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.DocumentPayment {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail DocumentPayment {request}", request.Id);
            result.Error("Failed Get Detail DocumentPayment", ex.Message);
        }
        return result;
    }
}

