using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetTaxSettingListRequest : ListRequest,IListRequest<GetTaxSettingListRequest>,IRequest<ListResponse<TaxSettingResponse>>
{
}

internal class GetTaxSettingListHandler : IRequestHandler<GetTaxSettingListRequest, ListResponse<TaxSettingResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetTaxSettingListHandler(
        ILogger<GetTaxSettingListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<TaxSettingResponse>> Handle(GetTaxSettingListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<TaxSettingResponse> result = new ListResponse<TaxSettingResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.TaxSetting>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.TaxSetting, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.TaxSetting, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.TaxSettingId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<TaxSettingResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List TaxSetting {request}", request);
            result.Error("Failed Get List TaxSetting", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.TaxSetting, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.TaxSetting, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.TaxSetting, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.TaxSetting, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "taxsettingid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _TaxSettingId))
							result_where = (d => d.TaxSettingId == _TaxSettingId);
						else
							result_where = (d => d.TaxSettingId == Guid.Empty);
					}
					else
						result_order = (d => d.TaxSettingId);
					break;

				case "coretaxsettingid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreTaxSettingId))
							result_where = (d => d.CoreTaxSettingId == _CoreTaxSettingId);
					}
					else
						result_order = (d => d.CoreTaxSettingId);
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

				case "iscontributionreturnfreeoftax":
					if(is_where)
					{
						if (bool.TryParse(search, out var _IsContributionReturnFreeofTax))
							result_where = (d => d.IsContributionReturnFreeofTax == _IsContributionReturnFreeofTax);
					}
					else
						result_order = (d => d.IsContributionReturnFreeofTax);
					break;

				case "isdeathretirementbenefitsfreeoftax":
					if(is_where)
					{
						if (bool.TryParse(search, out var _IsDeathRetirementBenefitsFreeofTax))
							result_where = (d => d.IsDeathRetirementBenefitsFreeofTax == _IsDeathRetirementBenefitsFreeofTax);
					}
					else
						result_order = (d => d.IsDeathRetirementBenefitsFreeofTax);
					break;

				case "pphfinalrate":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _PphFinalRate))
							result_where = (d => d.PphFinalRate == _PphFinalRate);
					}
					else
						result_order = (d => d.PphFinalRate);
					break;

				case "ptkpfinal":
					if(is_where)
					{
						if (decimal.TryParse(search, out var _Ptkpfinal))
							result_where = (d => d.Ptkpfinal == _Ptkpfinal);
					}
					else
						result_order = (d => d.Ptkpfinal);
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

