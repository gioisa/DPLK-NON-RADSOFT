namespace Radsoft.DPLK.Front.Core.Helpers;

public interface IValidateHelper
{
    Task<(bool Success, string Message)> Password(string password);
}

public class ValidateHelper : IValidateHelper
{
    private readonly IMediator _Mediator;

    public ValidateHelper(IMediator mediator)
    {
        _Mediator = mediator;
    }

    public async Task<(bool Success, string Message)> Password(string password)
    {
        var settingConfig = await _Mediator.Send(new GetConfigSettingRequest());
        if (!settingConfig.Succeeded)
            throw new Exception("Failed Config Setting", new Exception(settingConfig.GetErrorMessage()));

        string message = $"Password must {settingConfig.Data.PasswordMinimumLength} character length";
        List<string> messages = [];

        if (settingConfig.Data.PasswordMinimumUpperLowerCaseLetter)
            messages.Add("minimum one upper or lower case letter");
        if (settingConfig.Data.PasswordMinimumSpecialCharacter)
            messages.Add("minimum one symbol character");
        if (settingConfig.Data.PasswordMinimumOneNumber)
            messages.Add("minimum one numeric");

        if (messages.Count > 0)
            message += $" and contains {string.Join(", ", messages)}";

        if (password.Length >= settingConfig.Data.PasswordMinimumLength)
        {
            if (settingConfig.Data.PasswordMinimumUpperLowerCaseLetter && !password.Any(char.IsUpper))
                return (false, message);

            if (settingConfig.Data.PasswordMinimumUpperLowerCaseLetter && !password.Any(char.IsLower))
                return (false, message);

            if (settingConfig.Data.PasswordMinimumSpecialCharacter && !(password.Any(char.IsSymbol) || password.Any(char.IsPunctuation)))
                return (false, message);

            if (settingConfig.Data.PasswordMinimumOneNumber && !password.Any(char.IsNumber))
                return (false, message);

            return (true, "OK");
        }
        else
            return (false, message);
    }
}
