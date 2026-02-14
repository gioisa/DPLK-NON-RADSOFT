using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetBankByIdRequest : IRequest<ObjectResponse<BankResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetBankByIdHandler : IRequestHandler<GetBankByIdRequest, ObjectResponse<BankResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetBankByIdHandler(
        ILogger<GetBankByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<BankResponse>> Handle(GetBankByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<BankResponse> result = new ObjectResponse<BankResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Bank>()
                .Where(d => d.BankId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<BankResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.Bank {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Bank {request}", request.Id);
            result.Error("Failed Get Detail Bank", ex.Message);
        }
        return result;
    }
}

