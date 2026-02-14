using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantRiskProfileListRequest : ListRequest,IListRequest<GetParticipantRiskProfileListRequest>,IRequest<ListResponse<ParticipantRiskProfileResponse>>
{
}

internal class GetParticipantRiskProfileListHandler : IRequestHandler<GetParticipantRiskProfileListRequest, ListResponse<ParticipantRiskProfileResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantRiskProfileListHandler(
        ILogger<GetParticipantRiskProfileListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<ParticipantRiskProfileResponse>> Handle(GetParticipantRiskProfileListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<ParticipantRiskProfileResponse> result = new ListResponse<ParticipantRiskProfileResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile, bool>>> where = [];
			
            if (request.Filter != null && request.Filter.Count > 0)
			{
                var additionalFilter = request.Filter.Where(d => d.Field.Trim().ToLower() == "additional_filter").FirstOrDefault();
                if (additionalFilter != null)
                {
                    switch (additionalFilter.Search.Trim().ToLower())
                    {
                        case "with_answer":
                            query = query
                                .Include(d => d.ParticipantRiskProfileAnswer)
                                .AsQueryable();
                            break;
                    }
                }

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
					query = query.OrderBy(d => d.ParticipantRiskProfileId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<ParticipantRiskProfileResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List ParticipantRiskProfile {request}", request);
            result.Error("Failed Get List ParticipantRiskProfile", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "participantriskprofileid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _ParticipantRiskProfileId))
							result_where = (d => d.ParticipantRiskProfileId == _ParticipantRiskProfileId);
						else
							result_where = (d => d.ParticipantRiskProfileId == Guid.Empty);
					}
					else
						result_order = (d => d.ParticipantRiskProfileId);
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

				case "participantid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _ParticipantId))
							result_where = (d => d.ParticipantId == _ParticipantId);
						else
							result_where = (d => d.ParticipantId == Guid.Empty);
					}
					else
						result_order = (d => d.ParticipantId);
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

				case "coreparticipantid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreParticipantId))
							result_where = (d => d.CoreParticipantId == _CoreParticipantId);
					}
					else
						result_order = (d => d.CoreParticipantId);
					break;

				case "coreparticipantriskprofileid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreParticipantRiskProfileId))
							result_where = (d => d.CoreParticipantRiskProfileId == _CoreParticipantRiskProfileId);
					}
					else
						result_order = (d => d.CoreParticipantRiskProfileId);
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

