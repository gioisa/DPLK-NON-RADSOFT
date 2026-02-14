using FluentEmail.Core;
using FluentEmail.Core.Models;
using FluentEmail.Smtp;
using System.Net;
using System.Net.Mail;

namespace Radsoft.DPLK.Front.Core.Helpers;

public interface IFluentEmailHelper
{
    Task<IFluentEmail> Initialize(string name);
}

public class FluentEmailHelper : FluentEmail.Core.Email, IFluentEmailHelper
{
    private readonly IMediator _Mediator;

    public FluentEmailHelper(
        IMediator mediator
        ) : base()
    {
        _Mediator = mediator;
    }

    public async Task<IFluentEmail> Initialize(string name)
    {
        var emailConfig = await _Mediator.Send(new GetConfigEmailRequest());
        if (!emailConfig.Succeeded)
            throw new Exception("Failed Get Config Email", new Exception(emailConfig.GetErrorMessage()));


        var sender = new SmtpSender(() => new SmtpClient(emailConfig.Data.Smtp, emailConfig.Data.Port)
        {
            UseDefaultCredentials = false,
            EnableSsl = true,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            Credentials = new NetworkCredential
            {
                UserName = emailConfig.Data.Sender,
                Password = emailConfig.Data.Password
            }
        });

        DefaultSender = sender;

        return new Email
        {
            Data =
            {
                FromAddress = new Address(emailConfig.Data.Sender, name)
            }
        };
    }
}
