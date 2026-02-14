using Radsoft.DPLK.Front.Core.PenetapanArahanInvestasi.MappingFundMember.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Radsoft.DPLK.Front.Core.PenetapanArahanInvestasi.MappingFundMember.Command;

public class VerificationMappingFundMemberRequest : MappingFundMemberVerificationRequest,IRequest<StatusResponse>
{
}

internal class VerificationMappingFundMemberHandler : IRequestHandler<VerificationMappingFundMemberRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public VerificationMappingFundMemberHandler(ILogger<VerificationMappingFundMemberHandler> logger, IMapper mapper, IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(VerificationMappingFundMemberRequest request, CancellationToken cancellationToken)
    {
        var result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.MappingFundMember>()
                .Where(m => m.MappingFundMemberId == request.MappingFundMemberId).FirstOrDefaultAsync();

            if (existingItems != null)
            {
                existingItems.Status = request.Status.ToString();

                var commit = await _Context.UpdateSave(existingItems);
                if (commit.Success)
                {
                    result.OK();
                }
                else
                    result.Error("Error while commit at EditMappingFundMemberHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id MappingFundMember {request.MappingFundMemberId} Tidak Ditemukan");

            result.OK("Verification successful.");
            return result;
        }
        catch (Exception ex)
        {
            result.Error("An error occurred during verification.", ex.Message);
        }
        return result;
    }
}
