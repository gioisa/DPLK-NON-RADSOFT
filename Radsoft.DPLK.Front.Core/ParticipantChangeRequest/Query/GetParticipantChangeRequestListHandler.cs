using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantChangeRequestListRequest : ListRequest,IListRequest<GetParticipantChangeRequestListRequest>,IRequest<ListResponse<ParticipantChangeRequestResponse>>
{
}

internal class GetParticipantChangeRequestListHandler : IRequestHandler<GetParticipantChangeRequestListRequest, ListResponse<ParticipantChangeRequestResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantChangeRequestListHandler(
        ILogger<GetParticipantChangeRequestListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<ParticipantChangeRequestResponse>> Handle(GetParticipantChangeRequestListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<ParticipantChangeRequestResponse> result = new ListResponse<ParticipantChangeRequestResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest>()
                .Select(a => new Data.Model.ParticipantChangeRequest
                {
                    CreatedAt = a.CreatedAt,
                    CreatedBy = a.CreatedBy,
                    UpdatedAt = a.UpdatedAt,
                    UpdatedBy = a.UpdatedBy,
                    ParticipantChangeRequestId = a.ParticipantChangeRequestId,
                    ParticipantType = a.ParticipantType,
                    ParticipantId = a.ParticipantId,
                    CoreParticipantId = a.CoreParticipantId,
                    Status = a.Status
                })
                .AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.ParticipantChangeRequestId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<ParticipantChangeRequestResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List ParticipantChangeRequest {request}", request);
            result.Error("Failed Get List ParticipantChangeRequest", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "participantchangerequestid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _ParticipantChangeRequestId))
							result_where = (d => d.ParticipantChangeRequestId == _ParticipantChangeRequestId);
						else
							result_where = (d => d.ParticipantChangeRequestId == Guid.Empty);
					}
					else
						result_order = (d => d.ParticipantChangeRequestId);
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

				case "datachange":
					if(is_where)
					{
						result_where = (d => d.DataChange == System.Text.Encoding.UTF8.GetBytes(search));
					}
					else
						result_order = (d => d.DataChange);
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

				case "participanttype":
					if(is_where)
					{
						result_where = (d => d.ParticipantType.Trim().ToLower().Equals(search));
					}
					else
						result_order = (d => d.ParticipantType);
					break;

				case "status":
					if(is_where)
					{
						result_where = (d => d.Status.Trim().ToLower().Equals(search));
					}
					else
						result_order = (d => d.Status);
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

                case "groupparticipantid":
                    if (is_where)
                    {
                        if (Guid.TryParse(search, out var _GroupParticipantId))
                            result_where = (d =>
                                    d.ParticipantType == ParticipantType.Group.ToString() &&
                                    _Context.Entity<Data.Model.GroupParticipantMember>()
                                    .Any(a =>
                                        a.GroupParticipantMemberId == d.ParticipantId &&
                                        a.CoreGroupParticipantMemberId == d.CoreParticipantId &&
                                        a.GroupParticipantId == _GroupParticipantId
                                    )
                                );
                    }
                    break;
            }
        }
        return (result_where, result_order);
    }
    #endregion
}

