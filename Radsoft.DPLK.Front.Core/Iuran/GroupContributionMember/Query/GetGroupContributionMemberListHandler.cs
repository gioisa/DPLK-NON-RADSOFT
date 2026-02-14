using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupContributionMemberListRequest : ListRequest,IListRequest<GetGroupContributionMemberListRequest>,IRequest<ListResponse<GroupContributionMemberResponse>>
{
}

internal class GetGroupContributionMemberListHandler : IRequestHandler<GetGroupContributionMemberListRequest, ListResponse<GroupContributionMemberResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupContributionMemberListHandler(
        ILogger<GetGroupContributionMemberListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<GroupContributionMemberResponse>> Handle(GetGroupContributionMemberListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GroupContributionMemberResponse> result = new ListResponse<GroupContributionMemberResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupContributionMember>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContributionMember, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContributionMember, bool>>> where = [];
			
            if (request.Filter != null && request.Filter.Count > 0)
			{
				foreach (var f in request.Filter)
				{
					var obj = ListExpression(f.Search, f.Field, true);
					if (obj.where != null)
						where.Add(obj.where);
				}
			}
            
			if (where != null && where.Count > 0)
			{
				foreach (var w in where)
				{
					query = query.Where(w);
				}
			}
            
			if (request.Sort != null)
            {
				column_sort = ListExpression(request.Sort.Field, request.Sort.Field, false).order!;
				if(column_sort != null)
					query = request.Sort.Type == SortTypeEnum.ASC ? query.OrderBy(column_sort) : query.OrderByDescending(column_sort);
				else
					query = query.OrderBy(d=>d.GroupContributionMemberId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .Include(a => a.GroupParticipantMember)
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<GroupContributionMemberResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List GroupContributionMember {request}", request);
            result.Error("Failed Get List GroupContributionMember", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContributionMember, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContributionMember, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContributionMember, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContributionMember, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "groupcontributionmemberid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupContributionMemberId))
							result_where = (d => d.GroupContributionMemberId == _GroupContributionMemberId);
						else
							result_where = (d => d.GroupContributionMemberId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupContributionMemberId);
					break;

				case "contributionfeevalue":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _ContributionFeeValue))
							result_where = (d => d.ContributionFeeValue == _ContributionFeeValue);
					}
					else
						result_order = (d => d.ContributionFeeValue);
					break;

				case "createdat":
					if(is_where)
					{
						if (DateTime.TryParse(search, out var _CreatedAt))
							result_where = (d => d.CreatedAt == _CreatedAt);
					}
					else
						result_order = (d => d.CreatedAt);
					break;

				case "createdby":
					if(is_where)
					{
						result_where = (d => d.CreatedBy.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.CreatedBy);
					break;

				case "dblastupdate":
					if(is_where)
					{
						if (DateTime.TryParse(search, out var _DbLastUpdate))
							result_where = (d => d.DbLastUpdate == _DbLastUpdate);
					}
					else
						result_order = (d => d.DbLastUpdate);
					break;

				case "dbuserhost":
					if(is_where)
					{
						result_where = (d => d.DbUserHost.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.DbUserHost);
					break;

				case "dbusername":
					if(is_where)
					{
						result_where = (d => d.DbUserName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.DbUserName);
					break;

				case "dbts":
					if(is_where)
					{
						result_where = (d => d.Dbts == System.Text.Encoding.UTF8.GetBytes(search));
					}
					else
						result_order = (d => d.Dbts);
					break;

				case "employergrossamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _EmployerGrossAmount))
							result_where = (d => d.EmployerGrossAmount == _EmployerGrossAmount);
					}
					else
						result_order = (d => d.EmployerGrossAmount);
					break;

				case "employernetamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _EmployerNetAmount))
							result_where = (d => d.EmployerNetAmount == _EmployerNetAmount);
					}
					else
						result_order = (d => d.EmployerNetAmount);
					break;

				case "grossamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _GrossAmount))
							result_where = (d => d.GrossAmount == _GrossAmount);
					}
					else
						result_order = (d => d.GrossAmount);
					break;

				case "groupcontributionid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupContributionId))
							result_where = (d => d.GroupContributionId == _GroupContributionId);
						else
							result_where = (d => d.GroupContributionId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupContributionId);
					break;

				case "groupparticipantmemberid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupParticipantMemberId))
							result_where = (d => d.GroupParticipantMemberId == _GroupParticipantMemberId);
						else
							result_where = (d => d.GroupParticipantMemberId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupParticipantMemberId);
					break;

				case "netamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _NetAmount))
							result_where = (d => d.NetAmount == _NetAmount);
					}
					else
						result_order = (d => d.NetAmount);
					break;

				case "registrationfee":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _RegistrationFee))
							result_where = (d => d.RegistrationFee == _RegistrationFee);
					}
					else
						result_order = (d => d.RegistrationFee);
					break;

				case "updatedat":
					if(is_where)
					{
						if (DateTime.TryParse(search, out var _UpdatedAt))
							result_where = (d => d.UpdatedAt == _UpdatedAt);
					}
					else
						result_order = (d => d.UpdatedAt);
					break;

				case "updatedby":
					if(is_where)
					{
						result_where = (d => d.UpdatedBy.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.UpdatedBy);
					break;

                case "nip":
                    if (is_where)
                    {
                        result_where = (d => d.GroupParticipantMember.Nip.Trim().ToLower().Contains(search));
                    }
                    else
                        result_order = (d => d.GroupParticipantMember.Nip);
                    break;

                case "name":
                    if (is_where)
                    {
                        result_where = (d => d.GroupParticipantMember.Name.Trim().ToLower().Contains(search));
                    }
                    else
                        result_order = (d => d.GroupParticipantMember.Name);
                    break;

            }
        }
        return (result_where, result_order);
    }
    #endregion
}

