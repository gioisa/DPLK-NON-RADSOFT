namespace Radsoft.DPLK.Front.Core.Model;

public class MasterValueReferenceResponse : IMapResponse<MasterValueReferenceResponse, Radsoft.DPLK.Front.Data.Model.MasterValue>
{
    public Guid Id { get; set; }
    public long CoreId { get; set; }
    public MasterValueType Type { get; set; }
    public string Code { get; set; }
    public string Value { get; set; }
    public int Ordinal { get; set; }

    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.MasterValue, MasterValueReferenceResponse> map)
    {
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.MasterValueId))
            .ForMember(d => d.CoreId, opt => opt.MapFrom(s => s.CoreMasterValueId))
            .ForMember(d => d.Type, opt => opt.MapFrom(s => Enum.Parse<MasterValueType>(s.Type, true)))
            .ForMember(d => d.Value, opt => opt.MapFrom(s => s.V1))
            .ForMember(d => d.Ordinal, opt => opt.MapFrom(s => s.Ordinal ?? 0));
    }
}
