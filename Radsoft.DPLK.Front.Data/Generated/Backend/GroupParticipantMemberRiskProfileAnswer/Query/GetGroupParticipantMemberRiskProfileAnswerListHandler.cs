using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantMemberRiskProfileAnswerListRequest : ListRequest,IListRequest<GetGroupParticipantMemberRiskProfileAnswerListRequest>,IRequest<ListResponse<GroupParticipantMemberRiskProfileAnswerResponse>>
{
}

internal class GetGroupParticipantMemberRiskProfileAnswerListHandler : IRequestHandler<GetGroupParticipantMemberRiskProfileAnswerListRequest, ListResponse<GroupParticipantMemberRiskProfileAnswerResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantMemberRiskProfileAnswerListHandler(
        ILogger<GetGroupParticipantMemberRiskProfileAnswerListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<GroupParticipantMemberRiskProfileAnswerResponse>> Handle(GetGroupParticipantMemberRiskProfileAnswerListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GroupParticipantMemberRiskProfileAnswerResponse> result = new ListResponse<GroupParticipantMemberRiskProfileAnswerResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfileAnswer>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfileAnswer, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfileAnswer, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.GroupParticipantMemberRiskProfileAnswerId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<GroupParticipantMemberRiskProfileAnswerResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List GroupParticipantMemberRiskProfileAnswer {request}", request);
            result.Error("Failed Get List GroupParticipantMemberRiskProfileAnswer", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfileAnswer, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfileAnswer, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfileAnswer, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfileAnswer, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "groupparticipantmemberriskprofileanswerid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupParticipantMemberRiskProfileAnswerId))
							result_where = (d => d.GroupParticipantMemberRiskProfileAnswerId == _GroupParticipantMemberRiskProfileAnswerId);
						else
							result_where = (d => d.GroupParticipantMemberRiskProfileAnswerId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupParticipantMemberRiskProfileAnswerId);
					break;

				case "coregroupparticipantmemberriskprofileanswerid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantMemberRiskProfileAnswerId))
							result_where = (d => d.CoreGroupParticipantMemberRiskProfileAnswerId == _CoreGroupParticipantMemberRiskProfileAnswerId);
					}
					else
						result_order = (d => d.CoreGroupParticipantMemberRiskProfileAnswerId);
					break;

				case "coregroupparticipantmemberriskprofileid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantMemberRiskProfileId))
							result_where = (d => d.CoreGroupParticipantMemberRiskProfileId == _CoreGroupParticipantMemberRiskProfileId);
					}
					else
						result_order = (d => d.CoreGroupParticipantMemberRiskProfileId);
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

				case "groupparticipantmemberriskprofileid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupParticipantMemberRiskProfileId))
							result_where = (d => d.GroupParticipantMemberRiskProfileId == _GroupParticipantMemberRiskProfileId);
						else
							result_where = (d => d.GroupParticipantMemberRiskProfileId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupParticipantMemberRiskProfileId);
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

