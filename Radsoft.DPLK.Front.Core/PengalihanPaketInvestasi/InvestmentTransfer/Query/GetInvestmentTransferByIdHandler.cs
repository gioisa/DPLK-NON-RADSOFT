using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetInvestmentTransferByIdRequest : IRequest<ObjectResponse<InvestmentTransferResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetInvestmentTransferByIdHandler : IRequestHandler<GetInvestmentTransferByIdRequest, ObjectResponse<InvestmentTransferResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetInvestmentTransferByIdHandler(
        ILogger<GetInvestmentTransferByIdHandler> logger,
        IMapper mapper,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ObjectResponse<InvestmentTransferResponse>> Handle(GetInvestmentTransferByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<InvestmentTransferResponse> result = new ObjectResponse<InvestmentTransferResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer>()
                .Where(d => d.InvestmentTransferId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                var mvGender = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Gender));
                var mvReligion = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Religion));
                var mvPlaceOfBirthProvince = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Province));
                var mvAddressType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.AddressType));
                var mvRegion = await _Mediator.Send(new GetMasterValueRegionDetailRequest(item.MvUrbanVillage));

                result.Data = _Mapper.Map<InvestmentTransferResponse>(item);
                result.Data.PlaceOfBirthProvince = mvPlaceOfBirthProvince.ToReference(item.MvPlaceOfBirthProvince);
                result.Data.Gender = mvGender.ToReference(item.MvGender);
                result.Data.Religion = mvReligion.ToReference(item.MvReligion);
                result.Data.AddressType = mvAddressType.ToReference(item.MvAddressType);
                result.Data.Province = mvRegion.Data.Province;
                result.Data.Municipal = mvRegion.Data.Municipal;
                result.Data.District = mvRegion.Data.District;
                result.Data.UrbanVillage = mvRegion.Data.UrbanVillage;

                // Load ProductName
                if (item.CoreProductId.HasValue)
                {
                    var product = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Product>()
                        .Where(p => p.CoreProductId == item.CoreProductId.Value)
                        .Select(p => new { p.Name })
                        .AsNoTracking()
                        .FirstOrDefaultAsync(cancellationToken);
                    
                    if (product != null)
                    {
                        result.Data.ProductName = product.Name;
                    }
                }

                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.InvestmentTransfer {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail InvestmentTransfer {request}", request.Id);
            result.Error("Failed Get Detail InvestmentTransfer", ex.Message);
        }
        return result;
    }
}

