namespace Application.Settings.Email;

public class EmailSenderSettings : IEmailSenderSettings
{
    public string Host { get; set; } = string.Empty;

    public int Port { get; set; }

    public bool EnableSsl { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string FromName { get; set; } = string.Empty;

    public string FromAddress { get; set; } = string.Empty;
    public string LocalDomain { get; set; } = string.Empty;
}
