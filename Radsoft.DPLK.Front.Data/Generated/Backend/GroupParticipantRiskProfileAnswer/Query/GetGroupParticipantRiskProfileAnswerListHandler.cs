using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantRiskProfileAnswerListRequest : ListRequest,IListRequest<GetGroupParticipantRiskProfileAnswerListRequest>,IRequest<ListResponse<GroupParticipantRiskProfileAnswerResponse>>
{
}

internal class GetGroupParticipantRiskProfileAnswerListHandler : IRequestHandler<GetGroupParticipantRiskProfileAnswerListRequest, ListResponse<GroupParticipantRiskProfileAnswerResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantRiskProfileAnswerListHandler(
        ILogger<GetGroupParticipantRiskProfileAnswerListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<GroupParticipantRiskProfileAnswerResponse>> Handle(GetGroupParticipantRiskProfileAnswerListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GroupParticipantRiskProfileAnswerResponse> result = new ListResponse<GroupParticipantRiskProfileAnswerResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.GroupParticipantRiskProfileAnswerId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<GroupParticipantRiskProfileAnswerResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List GroupParticipantRiskProfileAnswer {request}", request);
            result.Error("Failed Get List GroupParticipantRiskProfileAnswer", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "groupparticipantriskprofileanswerid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupParticipantRiskProfileAnswerId))
							result_where = (d => d.GroupParticipantRiskProfileAnswerId == _GroupParticipantRiskProfileAnswerId);
						else
							result_where = (d => d.GroupParticipantRiskProfileAnswerId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupParticipantRiskProfileAnswerId);
					break;

				case "coregroupparticipantriskprofileanswerid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantRiskProfileAnswerId))
							result_where = (d => d.CoreGroupParticipantRiskProfileAnswerId == _CoreGroupParticipantRiskProfileAnswerId);
					}
					else
						result_order = (d => d.CoreGroupParticipantRiskProfileAnswerId);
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

				case "coreriskprofileanswerid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreRiskProfileAnswerId))
							result_where = (d => d.CoreRiskProfileAnswerId == _CoreRiskProfileAnswerId);
					}
					else
						result_order = (d => d.CoreRiskProfileAnswerId);
					break;

				case "coreriskprofilequestionid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreRiskProfileQuestionId))
							result_where = (d => d.CoreRiskProfileQuestionId == _CoreRiskProfileQuestionId);
					}
					else
						result_order = (d => d.CoreRiskProfileQuestionId);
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

				case "riskprofileanwsertext":
					if(is_where)
					{
						result_where = (d => d.RiskProfileAnwserText.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.RiskProfileAnwserText);
					break;

				case "riskprofilequestiontext":
					if(is_where)
					{
						result_where = (d => d.RiskProfileQuestionText.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.RiskProfileQuestionText);
					break;

				case "score":
					if(is_where)
					{
						if (int.TryParse(search, out var _Score))
							result_where = (d => d.Score == _Score);
					}
					else
						result_order = (d => d.Score);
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

