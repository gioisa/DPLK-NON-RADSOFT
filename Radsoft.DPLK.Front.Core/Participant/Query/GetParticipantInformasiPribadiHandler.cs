namespace Radsoft.DPLK.Front.Core.Query;

internal class GetParticipantInformasiPribadiHandler : IRequestHandler<GetParticipantInformasiPribadiRequest, ObjectResponse<ParticipantInformasiPribadiResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantInformasiPribadiHandler(
        ILogger<GetParticipantInformasiPribadiHandler> logger,
        IMapper mapper,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ObjectResponse<ParticipantInformasiPribadiResponse>> Handle(GetParticipantInformasiPribadiRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ParticipantInformasiPribadiResponse> result = new();
        try
        {
            #region Data
            var participant = await _Context.Entity<Data.Model.Participant>()
                .Where(a => a.ParticipantId == request.ParticipantId)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            var address = await _Context.Entity<Data.Model.ParticipantAddress>()
                .Where(a => a.ParticipantId == request.ParticipantId)
                .AsNoTracking()
                .ToListAsync();

            var addressIdentitas = address.Where(a => a.MvAddressType == "1").FirstOrDefault();
            var addressKantor = address.Where(a => a.MvAddressType == "2").FirstOrDefault();
            var addressKorespondensi = address.Where(a => a.MvAddressType == "3").FirstOrDefault();
            #endregion

            #region Master Value
            var gender = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Gender));
            var idCardtype = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.IdType));
            var maritalStatus = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.MaritalStatus));
            var occupation = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Occupation));
            var occupationStatus = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.OccupationStatus));
            var placeOfBirthProvince = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Province));
            var religion = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Religion));
            var addresstype = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.AddressType));
            var addressIdentitasRegion = await _Mediator.Send(new GetMasterValueRegionDetailRequest(addressIdentitas.MvUrbanVillage));
            var addressKantorRegion = await _Mediator.Send(new GetMasterValueRegionDetailRequest(addressKantor.MvUrbanVillage));
            var addressKorespondensiRegion = await _Mediator.Send(new GetMasterValueRegionDetailRequest(addressKorespondensi.MvUrbanVillage));
            var grade = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Grade));
            var position = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Position));

            #endregion

            result.Data = new ParticipantInformasiPribadiResponse
            {
                Info = _Mapper.Map<ParticipantResponse>(participant),
                AddressIdentitas = _Mapper.Map<ParticipantAddressResponse>(addressIdentitas),
                AddressKorespondensi = _Mapper.Map<ParticipantAddressResponse>(addressKorespondensi),
                AddressKantor = _Mapper.Map<ParticipantAddressResponse>(addressKantor)
            };

            result.Data.Info.Gender = gender.ToReference(participant.MvGender);
            result.Data.Info.IdCardType = idCardtype.ToReference(participant.MvIdCardType);
            result.Data.Info.MaritalStatus = maritalStatus.ToReference(participant.MvMaritalStatus);
            result.Data.Info.Occupation = occupation.ToReference(participant.MvOccupation);
            result.Data.Info.OccupationStatus = occupationStatus.ToReference(participant.MvOccupationStatus);
            result.Data.Info.PlaceOfBirthProvince = placeOfBirthProvince.ToReference(participant.MvPlaceOfBirthProvince);
            result.Data.Info.Religion = religion.ToReference(participant.MvReligion);
            result.Data.Info.Grade = grade.ToReference(participant.MvGrade);
            result.Data.Info.Position = grade.ToReference(participant.MvPosition);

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

            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Participant Informasi Pribadi");
            result.Error("Failed Get Participant Informasi Pribadi", ex.Message);
        }
        return result;
    }
}
