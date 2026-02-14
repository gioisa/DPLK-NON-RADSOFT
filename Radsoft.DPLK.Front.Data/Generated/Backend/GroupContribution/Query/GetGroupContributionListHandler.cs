using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupContributionListRequest : ListRequest,IListRequest<GetGroupContributionListRequest>,IRequest<ListResponse<GroupContributionResponse>>
{
}

internal class GetGroupContributionListHandler : IRequestHandler<GetGroupContributionListRequest, ListResponse<GroupContributionResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupContributionListHandler(
        ILogger<GetGroupContributionListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<GroupContributionResponse>> Handle(GetGroupContributionListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<GroupContributionResponse> result = new ListResponse<GroupContributionResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupContribution>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContribution, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContribution, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.GroupContributionId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<GroupContributionResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List GroupContribution {request}", request);
            result.Error("Failed Get List GroupContribution", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContribution, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContribution, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContribution, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.GroupContribution, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "groupcontributionid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _GroupContributionId))
							result_where = (d => d.GroupContributionId == _GroupContributionId);
						else
							result_where = (d => d.GroupContributionId == Guid.Empty);
					}
					else
						result_order = (d => d.GroupContributionId);
					break;

				case "contributiondate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _ContributionDate))
							result_where = (d => d.ContributionDate == _ContributionDate);
					}
					else
						result_order = (d => d.ContributionDate);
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

				case "coregroupcontributiongeneratedid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreGroupContributionGeneratedId))
							result_where = (d => d.CoreGroupContributionGeneratedId == _CoreGroupContributionGeneratedId);
					}
					else
						result_order = (d => d.CoreGroupContributionGeneratedId);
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

				case "paymentdate":
					if(is_where)
					{
						if (DateOnly.TryParse(search, out var _PaymentDate))
							result_where = (d => d.PaymentDate == _PaymentDate);
					}
					else
						result_order = (d => d.PaymentDate);
					break;

				case "status":
					if(is_where)
					{
						result_where = (d => d.Status.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Status);
					break;

				case "totalcontributionfeevalue":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _TotalContributionFeeValue))
							result_where = (d => d.TotalContributionFeeValue == _TotalContributionFeeValue);
					}
					else
						result_order = (d => d.TotalContributionFeeValue);
					break;

				case "totalemployergrossamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _TotalEmployerGrossAmount))
							result_where = (d => d.TotalEmployerGrossAmount == _TotalEmployerGrossAmount);
					}
					else
						result_order = (d => d.TotalEmployerGrossAmount);
					break;

				case "totalemployernetamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _TotalEmployerNetAmount))
							result_where = (d => d.TotalEmployerNetAmount == _TotalEmployerNetAmount);
					}
					else
						result_order = (d => d.TotalEmployerNetAmount);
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

				case "totalnetamount":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _TotalNetAmount))
							result_where = (d => d.TotalNetAmount == _TotalNetAmount);
					}
					else
						result_order = (d => d.TotalNetAmount);
					break;

				case "totalregistrationfee":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _TotalRegistrationFee))
							result_where = (d => d.TotalRegistrationFee == _TotalRegistrationFee);
					}
					else
						result_order = (d => d.TotalRegistrationFee);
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

