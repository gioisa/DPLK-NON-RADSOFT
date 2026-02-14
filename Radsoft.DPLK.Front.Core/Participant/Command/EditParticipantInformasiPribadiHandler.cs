namespace Radsoft.DPLK.Front.Core.Command;

internal class EditParticipantInformasiPribadiHandler : IRequestHandler<EditParticipantInformasiPribadiRequest, ObjectResponse<ParticipantInformasiPribadiIdResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditParticipantInformasiPribadiHandler(
        ILogger<EditParticipantInformasiPribadiHandler> logger,
        IMapper mapper,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ObjectResponse<ParticipantInformasiPribadiIdResponse>> Handle(EditParticipantInformasiPribadiRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ParticipantInformasiPribadiIdResponse> result = new();
        try
        {
            #region Participant
            var participant = await _Context.Entity<Data.Model.Participant>()
                .Where(a => a.ParticipantId == request.ParticipantId)
                .FirstOrDefaultAsync();

            if (participant is null)
            {
                result.BadRequest("Participant Data not found!");
                return result;
            }

            var dataParticipant = _Mapper.Map(request.Identitas, participant);
            dataParticipant.UpdatedAt = DateTime.Now;
            dataParticipant.UpdatedBy = request.UserAccountId.ToString();

            _Context.Update(dataParticipant);
            #endregion

            #region Address
            var address = await _Context.Entity<Data.Model.ParticipantAddress>()
                .Where(a => a.ParticipantId == request.ParticipantId)
                .ToListAsync();
            var addressIdentitas = address
                .Where(a => a.ParticipantAddressId == request.ParticipantAddressIdentitasId)
                .FirstOrDefault();
            var addressKantor = address
                .Where(a => a.ParticipantAddressId == request.ParticipantAddressKantorId)
                .FirstOrDefault();
            var addressKorespondensi = address
                .Where(a => a.ParticipantAddressId == request.ParticipantAddressKorespondasiId)
                .FirstOrDefault();

            var dataAddressIdentitas = _Mapper.Map(request.AddressIdentitas, addressIdentitas);
            dataAddressIdentitas.UpdatedAt = DateTime.Now;
            dataAddressIdentitas.UpdatedBy = request.UserAccountId.ToString();

            var dataAddressKantor = _Mapper.Map(request.AddressKantor, addressKantor);
            dataAddressKantor.UpdatedAt = DateTime.Now;
            dataAddressKantor.UpdatedBy = request.UserAccountId.ToString();

            var dataAddressKorespondensi = _Mapper.Map(request.AddressKorespondensi, addressKorespondensi);
            dataAddressKorespondensi.UpdatedAt = DateTime.Now;
            dataAddressKorespondensi.UpdatedBy = request.UserAccountId.ToString();

            _Context.Update(dataAddressIdentitas);
            _Context.Update(dataAddressKantor);
            _Context.Update(dataAddressKorespondensi);
            #endregion

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Update Participant Data Diri :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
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
            _Logger.LogError(ex, "Failed Edit Participant Informasi Pribadi");
            result.Error("Failed Edit Participant Informasi Pribadi", ex.Message);
        }
        return result;
    }
}
