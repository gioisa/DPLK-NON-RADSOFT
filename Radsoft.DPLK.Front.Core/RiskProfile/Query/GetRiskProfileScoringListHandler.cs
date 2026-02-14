using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetRiskProfileScoringListRequest : ListRequest,IListRequest<GetRiskProfileScoringListRequest>,IRequest<ListResponse<RiskProfileScoringResponse>>
{
}

internal class GetRiskProfileScoringListHandler : IRequestHandler<GetRiskProfileScoringListRequest, ListResponse<RiskProfileScoringResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetRiskProfileScoringListHandler(
        ILogger<GetRiskProfileScoringListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<RiskProfileScoringResponse>> Handle(GetRiskProfileScoringListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<RiskProfileScoringResponse> result = new ListResponse<RiskProfileScoringResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.RiskProfileScoring>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileScoring, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileScoring, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.RiskProfileScoringId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query.ToListAsync();

			result.List = _Mapper.Map<List<RiskProfileScoringResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List RiskProfileScoring {request}", request);
            result.Error("Failed Get List RiskProfileScoring", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileScoring, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileScoring, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileScoring, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.RiskProfileScoring, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "riskprofilescoringid":
					if(is_where)
					{
						if (long.TryParse(search, out var _RiskProfileScoringId))
							result_where = (d => d.RiskProfileScoringId == _RiskProfileScoringId);
					}
					else
						result_order = (d => d.RiskProfileScoringId);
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

				case "description":
					if(is_where)
					{
						result_where = (d => d.Description.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Description);
					break;

				case "profilename":
					if(is_where)
					{
						result_where = (d => d.ProfileName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ProfileName);
					break;

				case "scorefrom":
					if(is_where)
					{
						if (int.TryParse(search, out var _ScoreFrom))
							result_where = (d => d.ScoreFrom == _ScoreFrom);
					}
					else
						result_order = (d => d.ScoreFrom);
					break;

				case "scoreto":
					if(is_where)
					{
						if (int.TryParse(search, out var _ScoreTo))
							result_where = (d => d.ScoreTo == _ScoreTo);
					}
					else
						result_order = (d => d.ScoreTo);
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
                case "scorebetween":
                    if (is_where)
                    {
                        if (int.TryParse(search, out var _ScoreBetween))
                            result_where = (d => d.ScoreFrom <= _ScoreBetween && d.ScoreTo >= _ScoreBetween);
                    }
                    break;

            }
        }
        return (result_where, result_order);
    }
    #endregion
}

