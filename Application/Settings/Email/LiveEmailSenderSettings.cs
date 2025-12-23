using Microsoft.Extensions.Options;

namespace Application.Settings.Email;

public class LiveEmailSenderSettings(IOptionsMonitor<EmailSenderSettings> monitor) : IEmailSenderSettings
{
    public string Host => monitor.CurrentValue.Host;

    public int Port => monitor.CurrentValue.Port;

    public bool EnableSsl => monitor.CurrentValue.EnableSsl;

    public string UserName => monitor.CurrentValue.UserName;

    public string Password => monitor.CurrentValue.Password;

    public string FromName => monitor.CurrentValue.FromName;

    public string FromAddress => monitor.CurrentValue.FromAddress;
    
    public string LocalDomain => monitor.CurrentValue.LocalDomain;
}
