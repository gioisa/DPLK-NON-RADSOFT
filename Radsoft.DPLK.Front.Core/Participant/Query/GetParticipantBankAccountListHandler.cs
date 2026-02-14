using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantBankAccountListRequest : ListRequest,IListRequest<GetParticipantBankAccountListRequest>,IRequest<ListResponse<ParticipantBankAccountResponse>>
{
}

internal class GetParticipantBankAccountListHandler : IRequestHandler<GetParticipantBankAccountListRequest, ListResponse<ParticipantBankAccountResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantBankAccountListHandler(
        ILogger<GetParticipantBankAccountListHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ListResponse<ParticipantBankAccountResponse>> Handle(GetParticipantBankAccountListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<ParticipantBankAccountResponse> result = new ListResponse<ParticipantBankAccountResponse>();
        try
        {
			var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount>()
                .Select(a => new Data.Model.ParticipantBankAccount
                {
                    CreatedAt = a.CreatedAt,
                    CreatedBy = a.CreatedBy,
                    UpdatedAt = a.UpdatedAt,
                    UpdatedBy = a.UpdatedBy,
                    ParticipantBankAccountId = a.ParticipantBankAccountId,
                    ParticipantId = a.ParticipantId,
                    CoreParticipantBankAccountId = a.CoreParticipantBankAccountId,
                    CoreParticipantId = a.CoreParticipantId,
                    CoreBankId = a.CoreBankId,
                    CoreBankBranchId = a.CoreBankBranchId,
                    AccountName = a.AccountName,
                    AccountNumber = a.AccountNumber
                })
                .AsQueryable();

			#region Filter
			Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount, object>> column_sort = null;
			List<Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount, bool>>> where = [];
			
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
					query = query.OrderBy(d => d.ParticipantBankAccountId);
			}
			#endregion

			var query_count = query;
			if (request.Start.HasValue && request.Length.HasValue && request.Length > 0)
				query = query.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value);
            
			var data_list = await query
                    .AsNoTracking()
                    .ToListAsync();

            result.List = new List<ParticipantBankAccountResponse>();

            if (data_list != null && data_list.Count > 0)
            {
                var coreBankIds = data_list.Select(a => a.CoreBankId.Value).Distinct().ToList();
                var coreBankBranchIds = data_list.Select(a => a.CoreBankBranchId.Value).Distinct().ToList();

                var banks = await _Context.Entity<Data.Model.Bank>()
                    .Where(a => coreBankIds.Contains(a.CoreBankId))
                    .Select(a => new
                    {
                        a.CoreBankId,
                        a.Name
                    })
                    .AsNoTracking()
                    .ToListAsync();

                var bankBranchs = await _Context.Entity<Data.Model.BankBranch>()
                    .Where(a => coreBankBranchIds.Contains(a.CoreBankBranchId))
                    .Select(a => new
                    {
                        a.CoreBankBranchId,
                        a.Name
                    })
                    .AsNoTracking()
                    .ToListAsync();

                foreach (var item in data_list)
                {
                    var obj = _Mapper.Map<ParticipantBankAccountResponse>(item);
                    var bankObj = banks.Where(a => a.CoreBankId == item.CoreBankId).FirstOrDefault();
                    var bankBranchObj = bankBranchs.Where(a => a.CoreBankBranchId == item.CoreBankBranchId).FirstOrDefault();

                    obj.BankName = bankObj?.Name;
                    obj.BankBranchName = bankBranchObj?.Name;

                    result.List.Add(obj);
                }
            }

			result.Filtered = data_list.Count;
			result.Count = await query_count.CountAsync();
			result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get List ParticipantBankAccount {request}", request);
            result.Error("Failed Get List ParticipantBankAccount", ex.Message);
        }
        return result;
    }

    #region List Utility
	private (Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount, bool>> where, Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount, object>> order) ListExpression(string search, string field, bool is_where)
	{
		Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount, object>> result_order = null;
		Expression<Func<Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount, bool>> result_where = null;
        
        if (!string.IsNullOrWhiteSpace(search) && !string.IsNullOrWhiteSpace(field))
        {
            field = field.Trim().ToLower();
            search = search.Trim().ToLower();
            switch (field)
            {
				case "participantbankaccountid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _ParticipantBankAccountId))
							result_where = (d => d.ParticipantBankAccountId == _ParticipantBankAccountId);
						else
							result_where = (d => d.ParticipantBankAccountId == Guid.Empty);
					}
					else
						result_order = (d => d.ParticipantBankAccountId);
					break;

				case "accountname":
					if(is_where)
					{
						result_where = (d => d.AccountName.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AccountName);
					break;

				case "accountnumber":
					if(is_where)
					{
						result_where = (d => d.AccountNumber.Trim().ToLower().Contains(search));
					}
					else
						result_order = (d => d.AccountNumber);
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

				case "participantid":
					if(is_where)
					{
						if (Guid.TryParse(search, out var _ParticipantId))
							result_where = (d => d.ParticipantId == _ParticipantId);
						else
							result_where = (d => d.ParticipantId == Guid.Empty);
					}
					else
						result_order = (d => d.ParticipantId);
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

				case "coreparticipantbankaccountid":
					if(is_where)
					{
						if (long.TryParse(search, out var _CoreParticipantBankAccountId))
							result_where = (d => d.CoreParticipantBankAccountId == _CoreParticipantBankAccountId);
					}
					else
						result_order = (d => d.CoreParticipantBankAccountId);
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

