using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class SubmitPaymentOuterRequest
{
    [Required]
    public Guid IdBenefitPayment { get; set; }
    public List<FileModel> Attachment { get; set; }
}

public class SubmitPaymentInnerRequest : SubmitPaymentOuterRequest, IRequest<StatusResponse>
{
    [Required]
    public LoggedUserInfoModel LoggedUser { get; set; }
}
#endregion

internal class SubmitPaymentHandler : IRequestHandler<SubmitPaymentInnerRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public SubmitPaymentHandler(
        ILogger<SubmitPaymentHandler> logger,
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

    public async Task<StatusResponse> Handle(SubmitPaymentInnerRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            #region Data
            var data = await _Context.Entity<Data.Model.BenefitPayment>()
                .Where(_ => _.BenefitPaymentId == request.IdBenefitPayment)
                .FirstOrDefaultAsync();
            if (data == null)
            {
                result.NotFound();
                return result;
            }
            #endregion

            #region Validasi
            result = await Validate(data);
            if (!result.Succeeded)
                return result;
            #endregion

            #region Request Workflow
            //var requestWorkflow = await _mediator.Send(new RequestWorkflowRequestHandler
            //{
            //    LoggedUser = request.LoggedUser,
            //    DocumentNo = data.DocumentNo,
            //    Code = data.BenefitPaymentId.ToString(),
            //    WorkflowCode = "WFPMB-CRT",
            //    Subject = data.Name,
            //    Description = "Pembayaran",
            //    Data = JsonConvert.SerializeObject(new
            //    {
            //        data.Product.Code,
            //        Type = data.ParticipantType
            //    }),
            //    Attachment = request.Attachment
            //});

            //if (!requestWorkflow.Succeeded)
            //{
            //    result.Error("Error While Request Workflow", requestWorkflow.GetErrorMessage());
            //    return result;
            //}
            #endregion

            data.Status = StatusApproval.ProcessApproval.ToString();
            data.UpdatedAt = DateTime.Now;
            data.UpdatedBy = request.LoggedUser.UserAccountId.ToString();

            await _Context.UpdateSave(data);

            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add BenefitPayment {request}", request);
            result.Error("Failed Add BenefitPayment", ex.Message);
        }
        return result;
    }

    private async Task<StatusResponse> Validate(Data.Model.BenefitPayment data)
    {
        var result = new StatusResponse();
        try
        {
            result.OK();
            var messages = new List<string>();

            #region Benefit Payment Beneficiary
            var dataBenefitPaymentBeneficiary = await _Context.Entity<Data.Model.BenefitPaymentBeneficiary>()
                .AsNoTracking()
                .AnyAsync(_ => _.BenefitPaymentId == data.BenefitPaymentId);
            if (!dataBenefitPaymentBeneficiary)
                messages.Add("Data Data Penerima & Informasi Pembayaran Manfaat Belum Diisi.");
            #endregion

            #region Check Kelengkapan Dokumen
            //var checkFile = await _context.ListQuery<string>($@"
            //    WITH TEMP AS(
            //        SELECT A.*, B.Id IdRepository
            //        FROM [general].DocumentPayment A
            //        LEFT JOIN [general].Repository B ON B.Modul = A.Code AND B.Code = '{data.BenefitPaymentId}'
            //        WHERE A.ProductId = {data.Product.ProductId}
            //        AND A.MasterValueCode = '{data.MvPensionBenefitType}'
            //        ORDER BY A.Sort OFFSET 0 ROWS
            //    )
            //    SELECT X.Title
            //    FROM TEMP X
            //    WHERE X.IdRepository IS NULL;
            //");

            //if (checkFile.Success && checkFile.Result.Any())
            //    messages.AddRange(checkFile.Result.Select(_ => $"Data File {_} Belum Diupload.").ToList());
            #endregion

            if (messages.Any())
                result.NotAcceptable(JsonConvert.SerializeObject(messages));
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Submit Payment at Validate");
            result.Error("Failed Submit Payment at Validate", ex.Message);
        }
        return result;
    }
}

