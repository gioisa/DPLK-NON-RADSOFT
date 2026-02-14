namespace Radsoft.DPLK.Front.Core.Model;

public partial class UserAccountResponse: IMapResponse<UserAccountResponse, Radsoft.DPLK.Front.Data.Model.UserAccount>
{
	public Guid Id { get; set; }
    public UserRole Role { get; set; }
	public int AccessFailedCount { get; set; }
	public bool Active { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Email { get; set; }
	public bool Locked { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.UserAccount, UserAccountResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.UserAccountId))
            .ForMember(d => d.Role, opt => opt.MapFrom(s => (UserRole)s.Role));
    }
}

