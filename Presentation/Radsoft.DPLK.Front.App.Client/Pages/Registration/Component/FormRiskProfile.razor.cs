
using Microsoft.AspNetCore.Components.Forms;

namespace Radsoft.DPLK.Front.App.Client.Pages.Registration.Component;

public class FormRiskProfileQuestionViewModel
{
    public int Count { get; set; }
    public long IdQuestion { get; set; }
    public string Question { get; set; }
    public List<FormRiskProfileAnswerViewModel> Answers { get; set; } = [];
    public FormRiskProfileAnswerViewModel AnswerSelected { get; set; }
}

public class FormRiskProfileAnswerViewModel
{
    public long IdAnswer { get; set; }
    public string Answer { get; set; }
    public string Description { get; set; }
    public int Score { get; set; }
}

public partial class FormRiskProfile : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _ = GetRiskProfileQuestions();
        }

        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private IRiskProfileService _RiskProfileService { get; set; }
    [Inject]
    private IParticipantService _ParticipantService { get; set; }
    [CascadingParameter]
    private Index _Parent { get; set; }
    #endregion

    #region Field Element

    #endregion

    #region Field
    private List<FormRiskProfileQuestionViewModel> _Items = [];
    private string _RiskScoringProfileName = string.Empty;
    private int _RiskScoringValue = 0;
    private bool _RiskScoringIsLoading = false;
    #endregion

    #region Method
    private void QuestionAnswered(long idAnswer, FormRiskProfileQuestionViewModel model)
    {
        model.AnswerSelected = model.Answers.Where(a => a.IdAnswer == idAnswer).FirstOrDefault();
        StateHasChanged();

        _ = GetRiskProfileScoring();
    }

    private void DoGetRiskProfileScoring()
    {
        if (_Items.Any(_ => _.AnswerSelected == null))
        {
            _Snackbar.ShowWarning("Harap Isi Pertanyaan Yang Belum Diisi!");
            return;
        }

        _ = GetRiskProfileScoring();
    }

    private async Task GetRiskProfileQuestions()
    {
        _Parent.ShowLoading(true);

        try
        {
            var res = await _RiskProfileService.ListQuestion(new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new FilterRequest("additional_filter", "with_answer")
                ],
                Sort = new SortRequest("riskprofilequestionid", SortTypeEnum.ASC)
            });

            if (res.Succeeded)
            {
                int count = 65;
                _Items = [.. res.List.Select(a => new FormRiskProfileQuestionViewModel
                {
                    Count = count++,
                    IdQuestion = a.Id,
                    Question = a.Question,
                    Answers = [.. a.Answers.Select(b => new FormRiskProfileAnswerViewModel
                    {
                        IdAnswer = b.Id,
                        Answer = b.Answer,
                        Description = b.Description,
                        Score = b.Score
                    })]
                })];

                if (_Parent.ParticipantId != Guid.Empty)
                {
                    await GetParticipantRiskProfile();
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetRiskProfileQuestions :: {ex.Message}");
        }

        _Parent.ShowLoading(false);
    }

    private async Task GetRiskProfileScoring()
    {
        _RiskScoringIsLoading = true;
        StateHasChanged();

        try
        {
            var score = _Items.Any(a => a.AnswerSelected == null) ? 0 : _Items.Sum(a => a.AnswerSelected.Score);
            var res = await _RiskProfileService.ListScoring(new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new FilterRequest("scorebetween", $"{score}")
                ],
                Sort = new SortRequest("riskprofilescoringid", SortTypeEnum.ASC)
            });

            if (res.Succeeded)
            {
                var obj = res.List.FirstOrDefault();

                _RiskScoringProfileName = obj?.ProfileName ?? string.Empty;
                _RiskScoringValue = score;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetRiskProfileScoring :: {ex.Message}");
        }

        _RiskScoringIsLoading = false;
        StateHasChanged();
    }

    private async Task GetParticipantRiskProfile()
    {
        try
        {
            var res = await _ParticipantService.RiskProfileList(new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new FilterRequest("ParticipantId", _Parent.ParticipantId.ToString()),
                    new FilterRequest("additional_filter", "with_answer")
                ],
                Sort = new SortRequest("DataParticipantRiskProfileId", SortTypeEnum.ASC)
            });

            if (res.Succeeded)
            {
                var obj = res.List.FirstOrDefault();
                if (obj != null)
                {
                    _RiskScoringProfileName = obj?.ProfileName ?? string.Empty;
                    _RiskScoringValue = obj?.TotalScore ?? 0;

                    foreach (var item in obj.Answers)
                    {
                        var _obj = _Items.Where(a => a.IdQuestion == item.CoreRiskProfileQuestionId).FirstOrDefault();
                        _obj.AnswerSelected = _obj.Answers.Where(a => a.IdAnswer == item.CoreRiskProfileAnswerId).FirstOrDefault();
                    }
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetParticipantRiskProfile :: {ex.Message}");
        }
    }

    public async Task<StatusResponse> Save()
    {
        StatusResponse result = new();

        if (_Items.Any(a => a.AnswerSelected == null))
        {
            _Snackbar.ShowWarning("Harap Isi Pertanyaan Yang Belum Diisi!");
            return result;
        }

        if (!await _DialogService.Confirm())
            return result;

        _Parent.ShowLoading(true);

        try
        {
            var res = await _ParticipantService.RiskProfileSave(new ParticipantRiskProfileRequest
            {
                ParticipantId = _Parent.ParticipantId,
                ProfileName = _RiskScoringProfileName,
                TotalScore = _Items.Sum(a => a.AnswerSelected.Score),
                Answer = [.._Items.Select(a => new ParticipantRiskProfileAnswerRequest
                {
                    CoreRiskProfileQuestionId = a.IdQuestion,
                    RiskProfileQuestionText = a.Question,
                    CoreRiskProfileAnswerId = a.AnswerSelected.IdAnswer,
                    RiskProfileAnwserText = !string.IsNullOrEmpty(a.AnswerSelected.Description) ? $"{a.AnswerSelected.Answer} {a.AnswerSelected.Description}" : a.AnswerSelected.Answer,
                    Score = a.AnswerSelected.Score
                })]
            });

            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess($"Proses Berhasil.");
                result = res;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Save :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Save :: {ex.Message}");
        }

        _Parent.ShowLoading(false);

        return result;
    }
    #endregion
}
