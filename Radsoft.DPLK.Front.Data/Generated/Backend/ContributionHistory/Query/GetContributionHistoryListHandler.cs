using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetContributionHistoryListRequest : ListRequest,IListRequest<GetContributionHistoryListRequest>,IRequest<ListResponse<ContributionHistoryResponse>>
{
}

internal class GetContributionHistoryListHandler : IRequestHandler<GetContributionHistoryListRequest, ListResponse<ContributionHistoryResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetContributionHistoryListHandler(
        ILogger<GetContributionHistoryListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<ContributionHistoryResponse>> Handle(GetContributionHistoryListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<ContributionHistoryResponse> result = new ListResponse<ContributionHistoryResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.ContributionHistory>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.ContributionHistory, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.ContributionHistory, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.ContributionHistoryId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<ContributionHistoryResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List ContributionHistory {request}", request);
            result.Error("Failed Get List ContributionHistory", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.ContributionHistory, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.ContributionHistory, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.ContributionHistory, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.ContributionHistory, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "contributionhistoryid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _ContributionHistoryId))
							result_where = (d => d.ContributionHistoryId == _ContributionHistoryId);
						else
							result_where = (d => d.ContributionHistoryId == Guid.Empty);
					}
					else
						result_order = (d => d.ContributionHistoryId);
					break;

				case "bankinformation":
					if(is_where)
					{
						result_where = (d => d.BankInformation.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.BankInformation);
					break;

				case "contributionfee":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _ContributionFee))
							result_where = (d => d.ContributionFee == _ContributionFee);
					}
					else
						result_order = (d => d.ContributionFee);
					break;

				case "corecashrefid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreCashRefId))
							result_where = (d => d.CoreCashRefId == _CoreCashRefId);
					}
					else
						result_order = (d => d.CoreCashRefId);
					break;

				case "corecontributionid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreContributionId))
							result_where = (d => d.CoreContributionId == _CoreContributionId);
					}
					else
						result_order = (d => d.CoreContributionId);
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

				case "coreproductid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreProductId))
							result_where = (d => d.CoreProductId == _CoreProductId);
					}
					else
						result_order = (d => d.CoreProductId);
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

				case "employergrossamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _EmployerGrossAmount))
							result_where = (d => d.EmployerGrossAmount == _EmployerGrossAmount);
					}
					else
						result_order = (d => d.EmployerGrossAmount);
					break;

				case "employernetamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _EmployerNetAmount))
							result_where = (d => d.EmployerNetAmount == _EmployerNetAmount);
					}
					else
						result_order = (d => d.EmployerNetAmount);
					break;

				case "grossamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _GrossAmount))
							result_where = (d => d.GrossAmount == _GrossAmount);
					}
					else
						result_order = (d => d.GrossAmount);
					break;

				case "mvcontributionfeetype":
					if(is_where)
					{
						result_where = (d => d.MvContributionFeeType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvContributionFeeType);
					break;

				case "mvcontributiontype":
					if(is_where)
					{
						result_where = (d => d.MvContributionType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MvContributionType);
					break;

				case "netamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _NetAmount))
							result_where = (d => d.NetAmount == _NetAmount);
					}
					else
						result_order = (d => d.NetAmount);
					break;

				case "participanttype":
					if(is_where)
					{
						result_where = (d => d.ParticipantType.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.ParticipantType);
					break;

				case "registrationfee":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _RegistrationFee))
							result_where = (d => d.RegistrationFee == _RegistrationFee);
					}
					else
						result_order = (d => d.RegistrationFee);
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

