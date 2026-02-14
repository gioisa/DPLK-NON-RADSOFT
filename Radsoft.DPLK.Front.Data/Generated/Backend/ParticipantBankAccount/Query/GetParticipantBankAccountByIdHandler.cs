using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantBankAccountByIdRequest : IRequest<ObjectResponse<ParticipantBankAccountResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetParticipantBankAccountByIdHandler : IRequestHandler<GetParticipantBankAccountByIdRequest, ObjectResponse<ParticipantBankAccountResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantBankAccountByIdHandler(
        ILogger<GetParticipantBankAccountByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ParticipantBankAccountResponse>> Handle(GetParticipantBankAccountByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ParticipantBankAccountResponse> result = new ObjectResponse<ParticipantBankAccountResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount>()
                .Where(d => d.ParticipantBankAccountId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ParticipantBankAccountResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail ParticipantBankAccount {request}", request.Id);
            result.Error("Failed Get Detail ParticipantBankAccount", ex.Message);
        }
        return result;
    }
}

