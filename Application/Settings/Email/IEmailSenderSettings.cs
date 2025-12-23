namespace Application.Settings.Email;

public interface IEmailSenderSettings
{
    string Host { get; }
    int Port { get; }
    bool EnableSsl { get; }
    string UserName { get; }
    string Password { get; }
    string FromName { get; }
    string FromAddress { get; }
    string LocalDomain { get; }
}
