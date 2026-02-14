using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetInsuranceCompaniesByIdRequest : IRequest<ObjectResponse<InsuranceCompaniesResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetInsuranceCompaniesByIdHandler : IRequestHandler<GetInsuranceCompaniesByIdRequest, ObjectResponse<InsuranceCompaniesResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetInsuranceCompaniesByIdHandler(
        ILogger<GetInsuranceCompaniesByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<InsuranceCompaniesResponse>> Handle(GetInsuranceCompaniesByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<InsuranceCompaniesResponse> result = new ObjectResponse<InsuranceCompaniesResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.InsuranceCompanies>()
                .Where(d => d.InsuranceCompanyId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<InsuranceCompaniesResponse>(item);
                result.Data.BankName = await _Context.Entity<Data.Model.Bank>()
                    .Where(a => a.CoreBankId == item.CoreBankId)
                    .Select(a => a.Name)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.InsuranceCompanies {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail InsuranceCompanies {request}", request.Id);
            result.Error("Failed Get Detail InsuranceCompanies", ex.Message);
        }
        return result;
    }
}

