namespace Radsoft.DPLK.Front.Core.Model;

public class ParticipantInformasiPribadiRequest
{
    public ParticipantRequest Identitas { get; set; }
    public ParticipantAddressRequest AddressIdentitas { get; set; }
    public ParticipantAddressRequest AddressKantor { get; set; }
    public ParticipantAddressRequest AddressKorespondensi { get; set; }
}

public class AddParticipantInformasiPribadiRequest : ParticipantInformasiPribadiRequest, IRequest<ObjectResponse<ParticipantInformasiPribadiIdResponse>>
{
    public Guid UserAccountId { get; set; }
}

public class EditParticipantInformasiPribadiOuterRequest : ParticipantInformasiPribadiRequest
{
    public Guid ParticipantId { get; set; }
    public Guid ParticipantAddressIdentitasId { get; set; }
    public Guid ParticipantAddressKorespondasiId { get; set; }
    public Guid ParticipantAddressKantorId { get; set; }
}

public class EditParticipantInformasiPribadiRequest : EditParticipantInformasiPribadiOuterRequest, IRequest<ObjectResponse<ParticipantInformasiPribadiIdResponse>>
{
    public Guid UserAccountId { get; set; }
}