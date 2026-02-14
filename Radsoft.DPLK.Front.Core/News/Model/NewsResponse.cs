namespace Radsoft.DPLK.Front.Core.Model;

public partial class NewsResponse : IMapResponse<NewsResponse, Radsoft.DPLK.Front.Data.Model.News>
{
	public Guid Id { get; set; }
	public string Content { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateTime? ExpiredAt { get; set; }
	public string Title { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.News, NewsResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.NewsId));
    }
}

