using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupContributionPaymentCodeListRequest : ListRequest,IListRequest<GetGroupContributionPaymentCodeListRequest>,IRequest<ListResponse<GroupContributionPaymentCodeResponse>>
{
}

internal class GetGroupContributionPaymentCodeListHandler : IRequestHandler<GetGroupContributionPaymentCodeListRequest, ListResponse<GroupContributionPaymentCodeResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupContributionPaymentCodeListHandler(
        ILogger<GetGroupContributionPaymentCodeListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<GroupContributionPaymentCodeResponse>> Handle(GetGroupContributionPaymentCodeListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GroupContributionPaymentCodeResponse> result = new ListResponse<GroupContributionPaymentCodeResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode, bool>>> where = [];
			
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
					query = query.OrderBy(d => d.GroupContributionPaymentCodeId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<GroupContributionPaymentCodeResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List GroupContributionPaymentCode {request}", request);
            result.Error("Failed Get List GroupContributionPaymentCode", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "groupcontributionpaymentcodeid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupContributionPaymentCodeId))
							result_where = (d => d.GroupContributionPaymentCodeId == _GroupContributionPaymentCodeId);
						else
							result_where = (d => d.GroupContributionPaymentCodeId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupContributionPaymentCodeId);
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

				case "enddate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _EndDate))
							result_where = (d => d.EndDate == _EndDate);
					}
					else
						result_order = (d => d.EndDate);
					break;

				case "paymentcode":
					if(is_where)
					{
						result_where = (d => d.PaymentCode.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.PaymentCode);
					break;

				case "startdate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _StartDate))
							result_where = (d => d.StartDate == _StartDate);
					}
					else
						result_order = (d => d.StartDate);
					break;

				case "status":
					if(is_where)
					{
						result_where = (d => d.Status.Trim().ToLower().Equals(search));
					}
					else
						result_order = (d => d.Status);
					break;

                case "notstatus":
                    if (is_where)
                    {
                        result_where = (d => !d.Status.Trim().ToLower().Equals(search));
                    }
                    else
                        result_order = (d => d.Status);
                    break;

                case "totalgrossamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _TotalGrossAmount))
							result_where = (d => d.TotalGrossAmount == _TotalGrossAmount);
					}
					else
						result_order = (d => d.TotalGrossAmount);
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

