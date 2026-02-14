namespace Radsoft.DPLK.Front.Core.Command;

internal class AddParticipantInformasiPribadiHandler : IRequestHandler<AddParticipantInformasiPribadiRequest, ObjectResponse<ParticipantInformasiPribadiIdResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddParticipantInformasiPribadiHandler(
        ILogger<AddParticipantInformasiPribadiHandler> logger,
        IMapper mapper,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ObjectResponse<ParticipantInformasiPribadiIdResponse>> Handle(AddParticipantInformasiPribadiRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ParticipantInformasiPribadiIdResponse> result = new();
        try
        {
            var participant = _Mapper.Map<Data.Model.Participant>(request.Identitas);
            participant.CreatedAt = DateTime.Now;
            participant.CreatedBy = request.UserAccountId.ToString();
            participant.ParticipantId = Guid.NewGuid();

            var addressIdentitas = _Mapper.Map<Data.Model.ParticipantAddress>(request.AddressIdentitas);
            addressIdentitas.CreatedAt = DateTime.Now;
            addressIdentitas.CreatedBy = request.UserAccountId.ToString();
            addressIdentitas.ParticipantId = participant.ParticipantId;
            addressIdentitas.ParticipantAddressId = Guid.NewGuid();

            var addressKantor = _Mapper.Map<Data.Model.ParticipantAddress>(request.AddressKantor);
            addressKantor.CreatedAt = DateTime.Now;
            addressKantor.CreatedBy = request.UserAccountId.ToString();
            addressKantor.ParticipantId = participant.ParticipantId;
            addressKantor.ParticipantAddressId = Guid.NewGuid();

            var addressKorespondensi = _Mapper.Map<Data.Model.ParticipantAddress>(request.AddressKorespondensi);
            addressKorespondensi.CreatedAt = DateTime.Now;
            addressKorespondensi.CreatedBy = request.UserAccountId.ToString();
            addressKorespondensi.ParticipantId = participant.ParticipantId;
            addressKorespondensi.ParticipantAddressId = Guid.NewGuid();

            _Context.Add(new Data.Model.MapUserAccountParticipant
            {
                CreatedAt = DateTime.Now,
                CreatedBy = request.UserAccountId.ToString(),
                MapUserAccountParticipantId = Guid.NewGuid(),
                UserAccountId = request.UserAccountId,
                DataParticipantId = participant.ParticipantId,
                ParticipantType = ParticipantType.Individu.ToString(),
                IsPic = false,
                StatusParticipant = StatusApproval.Draft.ToString()
            });
            _Context.Add(participant);
            _Context.Add(addressIdentitas);
            _Context.Add(addressKantor);
            _Context.Add(addressKorespondensi);

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Add Participant Data Diri :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.Data = new ParticipantInformasiPribadiIdResponse
                {
                    ParticipantId = participant.ParticipantId,
                    ParticipantAddressIdentitasId = addressIdentitas.ParticipantAddressId,
                    ParticipantAddressKantorId = addressKantor.ParticipantAddressId,
                    ParticipantAddressKorespondensiId = addressKorespondensi.ParticipantAddressId
                };
                result.OK();
            }
            else
                result.Error("Something went wrong while commit at Add Participant Informasi Pribadi", commit.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add Participant Informasi Pribadi");
            result.Error("Failed Add Participant Informasi Pribadi", ex.Message);
        }
        return result;
    }
}
