namespace Radsoft.DPLK.Front.Core.Model;

public partial class ConfigResponse: IMapResponse<ConfigResponse, Radsoft.DPLK.Front.Data.Model.Config>
{
	public string ConfigId { get; set; }
	public ConfigCategory Category { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Name { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string Value { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Config, ConfigResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Category, opt => opt.MapFrom(s => Enum.Parse<ConfigCategory>(s.Category, true)));
    }
}

