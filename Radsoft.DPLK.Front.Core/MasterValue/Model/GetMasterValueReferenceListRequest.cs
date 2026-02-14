namespace Radsoft.DPLK.Front.Core.Model;

public class GetMasterValueReferenceListRequest : IRequest<ListResponse<MasterValueReferenceResponse>>
{
    public MasterValueType Type { get; set; }
    public Guid? Id { get; set; } = null;
    public long? CoreId { get; set; } = null;
    public long? ParentId { get; set; } = null;
    public string Code { get; set; } = null;
    public string Search { get; set; } = null;
    public int? Start { get; set; } = null;
    public int? Length { get; set; } = null;

    public GetMasterValueReferenceListRequest()
    {

    }

    public GetMasterValueReferenceListRequest(MasterValueType type)
    {
        Type = type;
    }

    public GetMasterValueReferenceListRequest(MasterValueType type, string code)
    {
        Type = type;
        Code = code;
    }
}
