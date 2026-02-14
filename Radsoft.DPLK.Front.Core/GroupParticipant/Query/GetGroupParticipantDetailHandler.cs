using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantDetailRequest : IRequest<ObjectResponse<GroupParticipantDetailResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantDetailHandler : IRequestHandler<GetGroupParticipantDetailRequest, ObjectResponse<GroupParticipantDetailResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantDetailHandler(
        ILogger<GetGroupParticipantDetailHandler> logger,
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

    public async Task<ObjectResponse<GroupParticipantDetailResponse>> Handle(GetGroupParticipantDetailRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantDetailResponse> result = new();
        try
        {
            #region Data
            var groupParticipant = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipant>()
                .Where(d => d.GroupParticipantId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            var address = await _Context.Entity<Data.Model.GroupParticipantAddress>()
                .Where(a => a.GroupParticipantId == request.Id)
                .AsNoTracking()
                .ToListAsync();

            var addressIdentitas = address.Where(a => a.MvAddressType == "1").FirstOrDefault();
            var addressKorespondensi = address.Where(a => a.MvAddressType == "3").FirstOrDefault();
            #endregion

            #region Master Value
            var mvCompanyAsset = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.CompanyAsset));
            var mvTypeOfEntity = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.TypeOfEntity));
            var addresstype = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.AddressType));
            var addressIdentitasRegion = await _Mediator.Send(new GetMasterValueRegionDetailRequest(addressIdentitas.MvUrbanVillage));
            var addressKorespondensiRegion = await _Mediator.Send(new GetMasterValueRegionDetailRequest(addressKorespondensi.MvUrbanVillage));
            #endregion


            result.Data = new GroupParticipantDetailResponse
            {
                Info = _Mapper.Map<GroupParticipantResponse>(groupParticipant),
                AddressIdentitas = _Mapper.Map<GroupParticipantAddressResponse>(addressIdentitas),
                AddressKorespondensi = _Mapper.Map<GroupParticipantAddressResponse>(addressKorespondensi),
                
            };

            result.Data.Info.CompanyAsset = mvCompanyAsset.ToReference(groupParticipant.MvCompanyAsset);
            result.Data.Info.TypeOfEntity = mvTypeOfEntity.ToReference(groupParticipant.MvTypeOfEntity);

            if (result.Data.Info.CoreProductId.HasValue)
            {
                var product = await _Context.Entity<Data.Model.Product>()
                    .Where(a => a.CoreProductId == result.Data.Info.CoreProductId.Value)
                    .AsNoTracking()
                    .Select(a => new
                    {
                        a.Code,
                        a.Name
                    })
                    .FirstOrDefaultAsync();

                result.Data.Info.ProductCode = product?.Code;
                result.Data.Info.ProductName = product?.Name;
            }

            if (result.Data.Info.CoreOrganizationId.HasValue)
            {
                var organization = await _Context.Entity<Data.Model.Organization>()
                    .Where(a => a.CoreOrganizationId == result.Data.Info.CoreOrganizationId.Value)
                    .AsNoTracking()
                    .Select(a => new
                    {
                        a.OrganizationName
                    })
                    .FirstOrDefaultAsync();

                result.Data.Info.OrganizationName = organization?.OrganizationName;
            }

            result.Data.AddressIdentitas.AddressType = addresstype.ToReference(addressIdentitas.MvAddressType);
            result.Data.AddressIdentitas.Province = addressIdentitasRegion.Data.Province;
            result.Data.AddressIdentitas.Municipal = addressIdentitasRegion.Data.Municipal;
            result.Data.AddressIdentitas.District = addressIdentitasRegion.Data.District;
            result.Data.AddressIdentitas.UrbanVillage = addressIdentitasRegion.Data.UrbanVillage;

            result.Data.AddressKorespondensi.AddressType = addresstype.ToReference(addressKorespondensi.MvAddressType);
            result.Data.AddressKorespondensi.Province = addressKorespondensiRegion.Data.Province;
            result.Data.AddressKorespondensi.Municipal = addressKorespondensiRegion.Data.Municipal;
            result.Data.AddressKorespondensi.District = addressKorespondensiRegion.Data.District;
            result.Data.AddressKorespondensi.UrbanVillage = addressKorespondensiRegion.Data.UrbanVillage;

            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipant {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipant", ex.Message);
        }
        return result;
    }
}

