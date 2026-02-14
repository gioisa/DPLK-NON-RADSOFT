using Newtonsoft.Json;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetFundListRequest : ListRequest,IListRequest<GetFundListRequest>,IRequest<ListResponse<FundResponse>>
{
}

internal class GetFundListHandler : IRequestHandler<GetFundListRequest, ListResponse<FundResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetFundListHandler(
        ILogger<GetFundListHandler> logger,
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

    public async Task<ListResponse<FundResponse>> Handle(GetFundListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<FundResponse> result = new ListResponse<FundResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.Fund>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.Fund, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.Fund, bool>>> where = [];
			
            if (request.Filter != null && request.Filter.Count > 0)
			{
                var additionalFilter = request.Filter.Where(d => d.Field.Trim().ToLower() == "additional_filter").FirstOrDefault();
                if (additionalFilter != null)
                {
                    var fundIds = request.Filter.Where(d => d.Field.Trim().ToLower() == "additional_filter_fund_ids").FirstOrDefault();
                    var fundIdValue = fundIds == null ? new List<long>() : JsonConvert.DeserializeObject<List<long>>(fundIds.Search.Trim());
                    var fundParticipantId = request.Filter.Where(d => d.Field.Trim().ToLower() == "additional_filter_participant_ids").FirstOrDefault();
                    var fundParticipantIdValue = fundParticipantId == null ? 0 : long.Parse(fundParticipantId.Search.Trim());
                    var fundParticipantType = request.Filter.Where(d => d.Field.Trim().ToLower() == "additional_filter_participant_type").FirstOrDefault();
                    var fundParticipantTypeValue = fundParticipantType == null ? string.Empty : fundParticipantType.Search.Trim();
                    var fundParticipantProductId = request.Filter.Where(d => d.Field.Trim().ToLower() == "additional_filter_participant_product_id").FirstOrDefault();
                    var fundParticipantProductIdValue = fundParticipantProductId == null ? 0 : long.Parse(fundParticipantProductId.Search.Trim());
                    switch (additionalFilter.Search.Trim().ToLower())
                    {
                        case "exclude_fund_ids":
                            query = query
                                .Where(_ => !fundIdValue.Contains(_.CoreFundId))
                                .AsQueryable();
                            break;
                        case "exist_fund_position_participant":
                            query = query.Where(d => _Context.Entity<Data.Model.FundPosition>().Any(a => a.CoreFundId == d.CoreFundId && a.CoreParticipantId == fundParticipantIdValue && a.ParticipantType == fundParticipantTypeValue && a.CoreProductId == fundParticipantProductIdValue)).AsQueryable();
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
					query = query.OrderBy(d=>d.FundId);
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
                var mvFundType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.FundType));
                var mvRiskAppetite = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.RiskAppetite));
                var mvCurrency = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Currency));

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<FundResponse>(item);

                    obj.FundType = mvFundType.ToReference(item.MvFundType);
                    obj.RiskAppetite = mvRiskAppetite.ToReference(item.MvRiskAppetite);
                    obj.Currency = mvCurrency.ToReference(item.MvCurrency);

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List Fund {request}", request);
            result.Error("Failed Get List Fund", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.Fund, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.Fund, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.Fund, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.Fund, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "fundid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _FundId))
							result_where = (d => d.FundId == _FundId);
						else
							result_where = (d => d.FundId == Guid.Empty);
					}
					else
						result_order = (d => d.FundId);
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

				case "description":
					if(is_where)
					{
						result_where = (d => d.Description.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Description);
					break;

				case "duedate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _DueDate))
							result_where = (d => d.DueDate == _DueDate);
					}
					else
						result_order = (d => d.DueDate);
					break;

				case "mvcurrency":
					if(is_where)
					{
						result_where = (d => d.MvCurrency.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvCurrency);
					break;

				case "mvfundtype":
					if(is_where)
					{
						result_where = (d => d.MvFundType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvFundType);
					break;

				case "mvriskappetite":
					if(is_where)
					{
						result_where = (d => d.MvRiskAppetite.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvRiskAppetite);
					break;
                case "mvriskappetitenames":
                    if (is_where)
                    {
                        var names = JsonConvert.DeserializeObject<List<string>>(search);

                        result_where = (d =>
                            _Context.Entity<Data.Model.MasterValue>()
                            .Any(_ =>
                                _.Code.Trim().ToLower().Equals(d.MvRiskAppetite) &&
                                names.Contains(_.V1.Trim().ToLower())
                            )
                        );
                    }
                    break;
                case "name":
					if(is_where)
					{
						result_where = (d => d.Name.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Name);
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

