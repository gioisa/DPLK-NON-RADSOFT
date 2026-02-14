namespace Radsoft.DPLK.Front.Core.Model;

public partial class RepositoryResponse : IMapResponse<RepositoryResponse, Radsoft.DPLK.Front.Data.Model.Repository>
{
	public Guid Id { get; set; }
	public string Code { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Description { get; set; }
	public string Extension { get; set; }
	public string FileName { get; set; }
	public string MimeType { get; set; }
	public string Modul { get; set; }
	public Guid? ModulId { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Repository, RepositoryResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.RepositoryId));
    }
}

