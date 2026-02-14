using Microsoft.AspNetCore.Mvc;

using Radsoft.DPLK.Front.Shared.Model;

namespace Radsoft.DPLK.Front.API.Controllers;

public class ParticipantController : BaseController<ParticipantController>
{
    #region Informasi Pribadi
    [HttpPost(template: "informasi_pribadi_add")]
    public async Task<IActionResult> InformasiPribadiAdd([FromBody] ParticipantInformasiPribadiRequest request)
    {
        return Wrapper(await _Mediator.Send(new AddParticipantInformasiPribadiRequest
        {
            UserAccountId = LoggedUser.User.UserAccountId,
            Identitas = request.Identitas,
            AddressIdentitas = request.AddressIdentitas,
            AddressKorespondensi = request.AddressKorespondensi,
            AddressKantor = request.AddressKantor
        }), request);
    }

    [HttpPost(template: "informasi_pribadi_edit")]
    public async Task<IActionResult> InformasiPribadiEdit([FromBody] EditParticipantInformasiPribadiOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new EditParticipantInformasiPribadiRequest
        {
            UserAccountId = LoggedUser.User.UserAccountId,
            ParticipantId = request.ParticipantId,
            ParticipantAddressIdentitasId = request.ParticipantAddressIdentitasId,
            ParticipantAddressKorespondasiId = request.ParticipantAddressKorespondasiId,
            ParticipantAddressKantorId = request.ParticipantAddressKantorId,
            Identitas = request.Identitas,
            AddressIdentitas = request.AddressIdentitas,
            AddressKorespondensi = request.AddressKorespondensi,
            AddressKantor = request.AddressKantor
        }));
    }

    [HttpGet(template: "informasi_pribadi_get/{participantId}")]
    public async Task<IActionResult> InformasiPribadiGet(Guid participantId)
    {
        var req = new GetParticipantInformasiPribadiRequest
        {
            ParticipantId = participantId
        };

        return Wrapper(await _Mediator.Send(req), req);
    }

    [HttpGet(template: "registration_info")]
    public async Task<IActionResult> RegistrationInfo()
    {
        return Wrapper(await _Mediator.Send(new GetParticipantRegistrationInfoRequest
        {
            UserAccountId = LoggedUser.User.UserAccountId
        }), new
        {
            UserAccountId = LoggedUser.User.UserAccountId
        });
    }
    #endregion

    #region Risk Profile
    [HttpPost(template: "risk_profile_save")]
    public async Task<IActionResult> RiskProfileSave([FromBody] ParticipantRiskProfileRequest request)
    {
        return Wrapper(await _Mediator.Send(new SaveParticipantRiskProfileRequest
        {
            ParticipantId = request.ParticipantId,
            Answer = request.Answer,
            ProfileName = request.ProfileName,
            TotalScore = request.TotalScore,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }

    [HttpPost(template: "risk_profile_list")]
    public async Task<IActionResult> RiskProfileList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetParticipantRiskProfileListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }
    #endregion

    #region Investment
    [HttpPost(template: "investment_list")]
    public async Task<IActionResult> InvestmentList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetParticipantInvestmentListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "investment_add")]
    public async Task<IActionResult> InvestmentAdd([FromBody] ParticipantInvestmentRequest request)
    {
        var add_request = _Mapper.Map<AddParticipantInvestmentRequest>(request);
        add_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(add_request), request);
    }

    [HttpPut(template: "investment_edit/{id}")]
    public async Task<IActionResult> InvestmentEdit(Guid id, [FromBody] ParticipantInvestmentRequest request)
    {
        var edit_request = _Mapper.Map<EditParticipantInvestmentRequest>(request);
        edit_request.Id = id;
        edit_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(edit_request), new { id, request });
    }
    #endregion

    #region Bank Account
    [HttpPost(template: "bank_account_list")]
    public async Task<IActionResult> BankAccountList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetParticipantBankAccountListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "bank_account_add")]
    public async Task<IActionResult> BankAccountAdd([FromBody] ParticipantBankAccountRequest request)
    {
        var add_request = _Mapper.Map<AddParticipantBankAccountRequest>(request);
        add_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(add_request), request);
    }

    [HttpPut(template: "bank_account_edit/{id}")]
    public async Task<IActionResult> BankAccountEdit(Guid id, [FromBody] ParticipantBankAccountRequest request)
    {
        var edit_request = _Mapper.Map<EditParticipantBankAccountRequest>(request);
        edit_request.Id = id;
        edit_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(edit_request), new { id, request });
    }

    [HttpDelete(template: "bank_account_delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Wrapper(await _Mediator.Send(new DeleteParticipantBankAccountRequest { Id = id, UserAccountId = LoggedUser.User.UserAccountId }), new { id });
    }
    #endregion

    #region Beneficiary
    [HttpPost(template: "beneficiary_list")]
    public async Task<IActionResult> BeneficiaryList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetParticipantBeneficiaryListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }
    #endregion

    [HttpPost(template: "submit")]
    public async Task<IActionResult> Submit()
    {
        return Wrapper(await _Mediator.Send(new SubmitParticipantRequest
        {
            UserAccountId = LoggedUser.User.UserAccountId
        }),new
        {
            UserAccountId = LoggedUser.User.UserAccountId
        });
    }

    [HttpGet(template: "get_mini_info/{participantId}")]
    public async Task<IActionResult> MiniInfo(long participantId)
    {
        return Wrapper(await _Mediator.Send(new GetParticipantMiniInfoRequest
        {
            ParticipantId = participantId
        }), new
        {
            ParticipantId = participantId
        });
    }
}
