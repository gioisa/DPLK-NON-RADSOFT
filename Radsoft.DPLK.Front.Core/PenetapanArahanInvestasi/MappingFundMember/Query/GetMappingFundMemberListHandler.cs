using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetMappingFundMemberListRequest : ListRequest,IListRequest<GetMappingFundMemberListRequest>,IRequest<ListResponse<MappingFundMemberResponse>>
{
}

internal class GetMappingFundMemberListHandler : IRequestHandler<GetMappingFundMemberListRequest, ListResponse<MappingFundMemberResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMappingFundMemberListHandler(
        ILogger<GetMappingFundMemberListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<MappingFundMemberResponse>> Handle(GetMappingFundMemberListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<MappingFundMemberResponse> result = new ListResponse<MappingFundMemberResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.MappingFundMember>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFundMember, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFundMember, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.MappingFundMemberId);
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
                var coreGroupParticipantMemberIds = data_list.Select(a => a.CoreGroupParticipantMemberId).Distinct().ToList();
                var groupParticipantMembers = await _Context.Entity<Data.Model.GroupParticipantMember>()
                    .Where(a => coreGroupParticipantMemberIds.Contains(a.CoreGroupParticipantMemberId))
                    .Select(a => new
                    {
                        a.CoreGroupParticipantMemberId,
                        a.Name
                    })
                    .AsNoTracking()
                    .ToListAsync();

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<MappingFundMemberResponse>(item);

                    obj.GroupParticipantMemberName = groupParticipantMembers.Where(a => a.CoreGroupParticipantMemberId == item.CoreGroupParticipantMemberId).Select(a => a.Name).FirstOrDefault();

                    result.List.Add(obj);
                }
            }


			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List MappingFundMember {request}", request);
            result.Error("Failed Get List MappingFundMember", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFundMember, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFundMember, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFundMember, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFundMember, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "mappingfundmemberid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _MappingFundMemberId))
							result_where = (d => d.MappingFundMemberId == _MappingFundMemberId);
						else
							result_where = (d => d.MappingFundMemberId == Guid.Empty);
					}
					else
						result_order = (d => d.MappingFundMemberId);
					break;

				case "coregroupparticipantmemberid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupParticipantMemberId))
							result_where = (d => d.CoreGroupParticipantMemberId == _CoreGroupParticipantMemberId);
					}
					else
						result_order = (d => d.CoreGroupParticipantMemberId);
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

				case "status":
					if(is_where)
					{
						result_where = (d => d.Status.Trim().ToLower().Contains(search));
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


            }
        }
        return (result_where, result_order);
    }
    #endregion
}

