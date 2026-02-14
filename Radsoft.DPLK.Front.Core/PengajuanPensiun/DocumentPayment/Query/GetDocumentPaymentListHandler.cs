using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetDocumentPaymentListRequest : ListRequest,IListRequest<GetDocumentPaymentListRequest>,IRequest<ListResponse<DocumentPaymentResponse>>
{
}

internal class GetDocumentPaymentListHandler : IRequestHandler<GetDocumentPaymentListRequest, ListResponse<DocumentPaymentResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetDocumentPaymentListHandler(
        ILogger<GetDocumentPaymentListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<DocumentPaymentResponse>> Handle(GetDocumentPaymentListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<DocumentPaymentResponse> result = new ListResponse<DocumentPaymentResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.DocumentPayment>().AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.DocumentPayment, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.DocumentPayment, bool>>> where = [];
			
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
					query = query.OrderBy(d=>d.DocumentPaymentId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

			result.List = _Mapper.Map<List<DocumentPaymentResponse>>(data_list);
			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List DocumentPayment {request}", request);
            result.Error("Failed Get List DocumentPayment", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.DocumentPayment, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.DocumentPayment, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.DocumentPayment, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.DocumentPayment, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "documentpaymentid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _DocumentPaymentId))
							result_where = (d => d.DocumentPaymentId == _DocumentPaymentId);
						else
							result_where = (d => d.DocumentPaymentId == Guid.Empty);
					}
					else
						result_order = (d => d.DocumentPaymentId);
					break;

				case "active":
					if(is_where)
					{
						if (bool.TryParse(search, out var _Active))
							result_where = (d => d.Active == _Active);
					}
					else
						result_order = (d => d.Active);
					break;

				case "code":
					if(is_where)
					{
						result_where = (d => d.Code.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Code);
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

				case "description":
					if(is_where)
					{
						result_where = (d => d.Description.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Description);
					break;

				case "fileextension":
					if(is_where)
					{
						result_where = (d => d.FileExtension.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.FileExtension);
					break;

				case "filemaxsize":
					if(is_where)
					{
						if (long.TryParse(search, out var _FileMaxSize))
							result_where = (d => d.FileMaxSize == _FileMaxSize);
					}
					else
						result_order = (d => d.FileMaxSize);
					break;

				case "ismandatory":
					if(is_where)
					{
						if (bool.TryParse(search, out var _IsMandatory))
							result_where = (d => d.IsMandatory == _IsMandatory);
					}
					else
						result_order = (d => d.IsMandatory);
					break;

				case "mastervaluecode":
					if(is_where)
					{
						result_where = (d => d.MasterValueCode.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MasterValueCode);
					break;

				case "mastervaluetext":
					if(is_where)
					{
						result_where = (d => d.MasterValueText.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.MasterValueText);
					break;

				case "sort":
					if(is_where)
					{
						if (int.TryParse(search, out var _Sort))
							result_where = (d => d.Sort == _Sort);
					}
					else
						result_order = (d => d.Sort);
					break;

				case "title":
					if(is_where)
					{
						result_where = (d => d.Title.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Title);
					break;

				case "type":
					if(is_where)
					{
						result_where = (d => d.Type.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.Type);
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

