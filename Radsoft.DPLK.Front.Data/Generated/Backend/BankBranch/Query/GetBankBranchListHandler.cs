using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetBankBranchListRequest : ListRequest,IListRequest<GetBankBranchListRequest>,IRequest<ListResponse<BankBranchResponse>>
{
}

internal class GetBankBranchListHandler : IRequestHandler<GetBankBranchListRequest, ListResponse<BankBranchResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetBankBranchListHandler(
        ILogger<GetBankBranchListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<BankBranchResponse>> Handle(GetBankBranchListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<BankBranchResponse> result = new ListResponse<BankBranchResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.BankBranch>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.BankBranch, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.BankBranch, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.BankBranchId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<BankBranchResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List BankBranch {request}", request);
            result.Error("Failed Get List BankBranch", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.BankBranch, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.BankBranch, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.BankBranch, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.BankBranch, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "bankbranchid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _BankBranchId))
							result_where = (d => d.BankBranchId == _BankBranchId);
						else
							result_where = (d => d.BankBranchId == Guid.Empty);
					}
					else
						result_order = (d => d.BankBranchId);
					break;

				case "addressline":
					if(is_where)
					{
						result_where = (d => d.AddressLine.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AddressLine);
					break;

				case "attn1":
					if(is_where)
					{
						result_where = (d => d.Attn1.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Attn1);
					break;

				case "attn2":
					if(is_where)
					{
						result_where = (d => d.Attn2.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Attn2);
					break;

				case "corebankbranchid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreBankBranchId))
							result_where = (d => d.CoreBankBranchId == _CoreBankBranchId);
					}
					else
						result_order = (d => d.CoreBankBranchId);
					break;

				case "corebankid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreBankId))
							result_where = (d => d.CoreBankId == _CoreBankId);
					}
					else
						result_order = (d => d.CoreBankId);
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

				case "email1":
					if(is_where)
					{
						result_where = (d => d.Email1.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Email1);
					break;

				case "email2":
					if(is_where)
					{
						result_where = (d => d.Email2.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Email2);
					break;

				case "fax1":
					if(is_where)
					{
						result_where = (d => d.Fax1.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Fax1);
					break;

				case "fax2":
					if(is_where)
					{
						result_where = (d => d.Fax2.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Fax2);
					break;

				case "name":
					if(is_where)
					{
						result_where = (d => d.Name.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Name);
					break;

				case "phone1":
					if(is_where)
					{
						result_where = (d => d.Phone1.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Phone1);
					break;

				case "phone2":
					if(is_where)
					{
						result_where = (d => d.Phone2.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Phone2);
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

