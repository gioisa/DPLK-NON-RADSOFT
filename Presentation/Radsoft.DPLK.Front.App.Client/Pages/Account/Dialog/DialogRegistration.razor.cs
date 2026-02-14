namespace Radsoft.DPLK.Front.App.Client.Pages.Account.Dialog
{
    public partial class DialogRegistration : ComponentBase
    {
        private string CurrentStep = "Initial";

        private void ShowNotRegistered()
        {
            CurrentStep = "NotRegistered";
        }

        private void ShowRegistered()
        {
            CurrentStep = "Registered";
        }

        private void ShowMemberType()
        {
            CurrentStep = "AsCompany";
        }
        private void BackToInitial()
        {
            CurrentStep = "Initial";
        }
        private void BackToPrevious()
        {
            CurrentStep = "Registered";
        }
    }
}
