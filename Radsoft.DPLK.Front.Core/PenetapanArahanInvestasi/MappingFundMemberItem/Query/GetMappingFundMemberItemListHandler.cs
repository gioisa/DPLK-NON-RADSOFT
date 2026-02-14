using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetMappingFundMemberItemListRequest : ListRequest,IListRequest<GetMappingFundMemberItemListRequest>,IRequest<ListResponse<MappingFundMemberItemResponse>>
{
}

internal class GetMappingFundMemberItemListHandler : IRequestHandler<GetMappingFundMemberItemListRequest, ListResponse<MappingFundMemberItemResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMappingFundMemberItemListHandler(
        ILogger<GetMappingFundMemberItemListHandler> logger,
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

    public async Task<ListResponse<MappingFundMemberItemResponse>> Handle(GetMappingFundMemberItemListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<MappingFundMemberItemResponse> result = new ListResponse<MappingFundMemberItemResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.MappingFundMemberItemId);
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
                var coreFundIds = data_list.Select(a => a.CoreFundId).Distinct().ToList();
                var funds = await _Context.Entity<Data.Model.Fund>()
                    .Where(a => coreFundIds.Contains(a.CoreFundId))
                    .Select(a => new
                    {
                        a.CoreFundId,
                        a.Name,
                        a.Description,
                        a.MvFundType,
                        a.MvRiskAppetite,
                        a.MvCurrency
                    })
                    .AsNoTracking()
                    .ToListAsync();

                var mvFundType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.FundType));
                var mvRiskAppetite = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.RiskAppetite));
                var mvCurrency = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Currency));

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<MappingFundMemberItemResponse>(item);
                    var fund = funds.Where(a => a.CoreFundId == item.CoreFundId).FirstOrDefault();

                    if (fund is not null)
                    {
                        obj.FundName = fund?.Name;
                        obj.FundDescription = fund?.Description;
                        obj.FundType = mvFundType.ToReference(fund?.MvFundType);
                        obj.FundRisk = mvRiskAppetite.ToReference(fund?.MvRiskAppetite);
                        obj.FundCurrency = mvCurrency.ToReference(fund?.MvCurrency);
                    }

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List MappingFundMemberItem {request}", request);
            result.Error("Failed Get List MappingFundMemberItem", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "mappingfundmemberitemid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _MappingFundMemberItemId))
							result_where = (d => d.MappingFundMemberItemId == _MappingFundMemberItemId);
						else
							result_where = (d => d.MappingFundMemberItemId == Guid.Empty);
					}
					else
						result_order = (d => d.MappingFundMemberItemId);
					break;

				case "corefundid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreFundId))
							result_where = (d => d.CoreFundId == _CoreFundId);
					}
					else
						result_order = (d => d.CoreFundId);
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

				case "persentase":
					if(is_where)
					{
						if (int.TryParse(search, out var _Persentase))
							result_where = (d => d.Persentase == _Persentase);
					}
					else
						result_order = (d => d.Persentase);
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

