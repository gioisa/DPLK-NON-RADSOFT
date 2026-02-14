using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetMappingFundListRequest : ListRequest,IListRequest<GetMappingFundListRequest>,IRequest<ListResponse<MappingFundResponse>>
{
}

internal class GetMappingFundListHandler : IRequestHandler<GetMappingFundListRequest, ListResponse<MappingFundResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMappingFundListHandler(
        ILogger<GetMappingFundListHandler> logger,
        IMapper mapper,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ListResponse<MappingFundResponse>> Handle(GetMappingFundListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<MappingFundResponse> result = new ListResponse<MappingFundResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.MappingFund>()
                .Include(i => i.MappingFundItem)
                .Include(i => i.MappingFundMember)
                    .ThenInclude(i => i.MappingFundMemberItem).AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFund, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFund, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.MappingFundId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = [];

            if (data_list is not null && data_list.Count > 0)
            {
                var participant = new List<Data.Model.Participant>();
                var groupParticipant = new List<Data.Model.GroupParticipant>();

                if (data_list.Any(d => d.ParticipantType == ParticipantType.Individu.ToString()))
                {
                    var coreParticipantIds = data_list
                        .Where(d => d.ParticipantType == ParticipantType.Individu.ToString())
                        .Select(d => d.CoreParticipantId)
                        .ToList();
                    participant = await _Context.Entity<Data.Model.Participant>()
                        .Where(d => coreParticipantIds.Contains(d.CoreParticipantId))
                        .ToListAsync();
                }

                if (data_list.Any(d => d.ParticipantType == ParticipantType.Group.ToString()))
                {
                    var coreGroupParticipantIds = data_list
                        .Where(d => d.ParticipantType == ParticipantType.Group.ToString())
                        .Select(d => d.CoreParticipantId)
                        .ToList();
                    groupParticipant = await _Context.Entity<Data.Model.GroupParticipant>()
                        .Where(d => coreGroupParticipantIds.Contains(d.CoreGroupParticipantId))
                        .ToListAsync();
                }

                var mvRiskAppetite = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.RiskAppetite));

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<MappingFundResponse>(item);

                    if (obj.ParticipantType == ParticipantType.Individu)
                    {
                        var _participant = participant
                            .Where(a => a.CoreParticipantId == item.CoreParticipantId)
                            .FirstOrDefault();
                        obj.ParticipantName = _participant?.Name;
                        obj.ParticipantNumber = _participant?.DocumentNo;
                    }
                    else if (obj.ParticipantType == ParticipantType.Group)
                    {
                        var _participant = groupParticipant
                            .Where(a => a.CoreGroupParticipantId == item.CoreParticipantId)
                            .FirstOrDefault();
                        obj.ParticipantName = _participant?.Name;
                        obj.ParticipantNumber = _participant?.DocumentNo;
                    }
                    obj.RiskAppetite = mvRiskAppetite.ToReference(item.MvRiskAppetite);

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List MappingFund {request}", request);
            result.Error("Failed Get List MappingFund", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFund, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFund, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFund, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFund, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "mappingfundid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _MappingFundId))
							result_where = (d => d.MappingFundId == _MappingFundId);
						else
							result_where = (d => d.MappingFundId == Guid.Empty);
					}
					else
						result_order = (d => d.MappingFundId);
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

				case "effectivedate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _EffectiveDate))
							result_where = (d => d.EffectiveDate == _EffectiveDate);
					}
					else
						result_order = (d => d.EffectiveDate);
					break;

				case "mvriskappetite":
					if(is_where)
					{
						result_where = (d => d.MvRiskAppetite.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvRiskAppetite);
					break;

				case "participanttype":
					if(is_where)
					{
						result_where = (d => d.ParticipantType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ParticipantType);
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

