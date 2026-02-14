using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetBenefitPaymentBeneficiaryByIdRequest : IRequest<ObjectResponse<BenefitPaymentBeneficiaryResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetBenefitPaymentBeneficiaryByIdHandler : IRequestHandler<GetBenefitPaymentBeneficiaryByIdRequest, ObjectResponse<BenefitPaymentBeneficiaryResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetBenefitPaymentBeneficiaryByIdHandler(
        ILogger<GetBenefitPaymentBeneficiaryByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<BenefitPaymentBeneficiaryResponse>> Handle(GetBenefitPaymentBeneficiaryByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<BenefitPaymentBeneficiaryResponse> result = new ObjectResponse<BenefitPaymentBeneficiaryResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary>()
                .Where(d => d.BenefitPaymentBeneficiaryId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<BenefitPaymentBeneficiaryResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail BenefitPaymentBeneficiary {request}", request.Id);
            result.Error("Failed Get Detail BenefitPaymentBeneficiary", ex.Message);
        }
        return result;
    }
}

