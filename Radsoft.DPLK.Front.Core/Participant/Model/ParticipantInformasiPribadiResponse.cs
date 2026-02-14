namespace Radsoft.DPLK.Front.Core.Model;

public class ParticipantInformasiPribadiIdResponse
{
    public Guid ParticipantId { get; set; }
    public Guid ParticipantAddressIdentitasId { get; set; }
    public Guid ParticipantAddressKantorId { get; set; }
    public Guid ParticipantAddressKorespondensiId { get; set; }
}

public class ParticipantInformasiPribadiResponse
{
    public ParticipantResponse Info { get; set; }
    public ParticipantAddressResponse AddressIdentitas { get; set; }
    public ParticipantAddressResponse AddressKantor { get; set; }
    public ParticipantAddressResponse AddressKorespondensi { get; set; }
}
