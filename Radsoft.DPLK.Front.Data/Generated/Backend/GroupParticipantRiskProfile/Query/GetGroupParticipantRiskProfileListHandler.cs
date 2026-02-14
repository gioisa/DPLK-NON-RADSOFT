using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantRiskProfileListRequest : ListRequest,IListRequest<GetGroupParticipantRiskProfileListRequest>,IRequest<ListResponse<GroupParticipantRiskProfileResponse>>
{
}

internal class GetGroupParticipantRiskProfileListHandler : IRequestHandler<GetGroupParticipantRiskProfileListRequest, ListResponse<GroupParticipantRiskProfileResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantRiskProfileListHandler(
        ILogger<GetGroupParticipantRiskProfileListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<GroupParticipantRiskProfileResponse>> Handle(GetGroupParticipantRiskProfileListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GroupParticipantRiskProfileResponse> result = new ListResponse<GroupParticipantRiskProfileResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfile>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfile, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfile, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.GroupParticipantRiskProfileId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<GroupParticipantRiskProfileResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List GroupParticipantRiskProfile {request}", request);
            result.Error("Failed Get List GroupParticipantRiskProfile", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfile, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfile, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfile, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfile, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "groupparticipantriskprofileid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupParticipantRiskProfileId))
							result_where = (d => d.GroupParticipantRiskProfileId == _GroupParticipantRiskProfileId);
						else
							result_where = (d => d.GroupParticipantRiskProfileId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupParticipantRiskProfileId);
					break;

				case "coregroupparticipantid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantId))
							result_where = (d => d.CoreGroupParticipantId == _CoreGroupParticipantId);
					}
					else
						result_order = (d => d.CoreGroupParticipantId);
					break;

				case "coregroupparticipantriskprofileid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantRiskProfileId))
							result_where = (d => d.CoreGroupParticipantRiskProfileId == _CoreGroupParticipantRiskProfileId);
					}
					else
						result_order = (d => d.CoreGroupParticipantRiskProfileId);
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

				case "date":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _Date))
							result_where = (d => d.Date == _Date);
					}
					else
						result_order = (d => d.Date);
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

				case "groupparticipantid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupParticipantId))
							result_where = (d => d.GroupParticipantId == _GroupParticipantId);
						else
							result_where = (d => d.GroupParticipantId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupParticipantId);
					break;

				case "profilename":
					if(is_where)
					{
						result_where = (d => d.ProfileName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ProfileName);
					break;

				case "totalscore":
					if(is_where)
					{
						if (int.TryParse(search, out var _TotalScore))
							result_where = (d => d.TotalScore == _TotalScore);
					}
					else
						result_order = (d => d.TotalScore);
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


            }
        }
        return (result_where, result_order);
    }
    #endregion
}

