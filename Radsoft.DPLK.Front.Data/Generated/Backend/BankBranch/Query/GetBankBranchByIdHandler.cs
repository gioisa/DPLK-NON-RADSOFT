using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetBankBranchByIdRequest : IRequest<ObjectResponse<BankBranchResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetBankBranchByIdHandler : IRequestHandler<GetBankBranchByIdRequest, ObjectResponse<BankBranchResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetBankBranchByIdHandler(
        ILogger<GetBankBranchByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<BankBranchResponse>> Handle(GetBankBranchByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<BankBranchResponse> result = new ObjectResponse<BankBranchResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.BankBranch>()
                .Where(d => d.BankBranchId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<BankBranchResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.BankBranch {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail BankBranch {request}", request.Id);
            result.Error("Failed Get Detail BankBranch", ex.Message);
        }
        return result;
    }
}

