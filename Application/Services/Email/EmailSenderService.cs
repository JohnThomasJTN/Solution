using Application.Settings.Email;
using Domain.Entities;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using MimeKit;
using Org.BouncyCastle.Asn1.Cmp;
using Org.BouncyCastle.Ocsp;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Text.Unicode;
using System.Xml;
using System.Xml.Linq;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;
using static System.Collections.Specialized.BitVector32;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Services.Email;

public class EmailSenderService(IEmailSenderSettings emailSettings, ILogger<EmailSenderService> logger) : IEmailSenderService<AppUser>
{
    public async Task SendConfirmationLinkAsync(AppUser user, string email, string confirmationLink)
    {
        var userName = user.UserName ?? "";
        var userEmail = email;
        var htmlTemplate = GetEmailTemplate("ConfirmAccount.html");
        string cid = "email-open";
        string image = "email-open.png";

        var textBody = $@"Hello {userName},

            Thanks for signing up with Solution.

            Please confirm your account by clicking the link below:
            {confirmationLink}

            If the link above does not work, copy and paste it into your browser address bar.

            If you did not sign up for this account, you can ignore this email.

            Best regards,
            The Solution Team";

        var htmlBody = htmlTemplate
            .Replace("{UserName}", userName)
            .Replace("{ConfirmationLink}", confirmationLink);

        await SendEmailAsync(email, userName, "Confirm You Account - Solution", textBody, htmlBody, cid, image);
    }

    public async Task SendPasswordResetCodeAsync(AppUser user, string email, string resetCode)
    {
        var userName = user.UserName ?? "";
        var userEmail = email;
        var htmlTemplate = GetEmailTemplate("PasswordResetCode");
        string cid = "code";
        string image = "code.png";

        var textBody = $@"Hello {userName},
        
        We recieved a request to send a password reset code: 
        {resetCode}

        If you did not request this code, you can ignore this email.

        Best regards,
        The Solution Team";

        var htmlBody = htmlTemplate
            .Replace("{UserName}", userName)
            .Replace("{ResetCode}", resetCode);

        await SendEmailAsync(email, userName, "Your Password Reset Code - Solution", textBody, htmlBody, cid, image);
    }

    public async Task SendPasswordResetLinkAsync(AppUser user, string email, string resetLink)
    {
        var userName = user.UserName ?? "";
        var userEmail = email;
        var htmlTemplate = GetEmailTemplate("PasswordResetLink");
        string cid = "reset-password";
        string image = "reset-password.png";

        var textBody = $@"Hello {userName}
        
        We recieved a request to send a password reset link:
        {resetLink}

        If the link above does not work, copy and paste it into your browser address bar.

        If you did not request this password reset link, you can ignore this email.

        Best regards,
        The Solution Team";

        var htmlBody = htmlTemplate
            .Replace("{UserName}", userName)
            .Replace("{ResetLink}", resetLink);

        await SendEmailAsync(email, userName, "Your Password Reset Link - Solution", textBody, htmlBody, cid, image);
    }

    public async Task SendEmailAsync(string toAddress, string toName, string subject, string textBody, string htmlBody, string? cid, string? imageName)
    {
        await CreateAndSendEmailAsync(toAddress, toName, subject, textBody, htmlBody, cid, imageName);
    }

    private async Task<bool> CreateAndSendEmailAsync(string toAddress, string toName, string subject, string textBody, string htmlBody, string? cid, string? imageName)
    {
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(emailSettings.FromName ?? "", emailSettings.FromAddress));
        message.To.Add(new MailboxAddress(toName ?? "", toAddress));
        message.Subject = subject;        

        // This has to come before anything can be added to the body
        var messageBody = new BodyBuilder
        {
            HtmlBody = htmlBody,
            TextBody = textBody
        };

        try
        {
            using (var imageStream = GetEmbeddedResourceStream(imageName))
            {
                var imageAttachment = messageBody.LinkedResources.Add(imageName, imageStream);
                imageAttachment.ContentId = cid;
                imageAttachment.ContentDisposition = new ContentDisposition(ContentDisposition.Inline);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning("Could not attach email image: {Message}", ex.Message);
        }
        
        // Make sure all things are above here that need to be added to the body
        message.Body = messageBody.ToMessageBody();     

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(emailSettings.Host, emailSettings.Port, emailSettings.EnableSsl);
            await client.AuthenticateAsync(emailSettings.UserName, emailSettings.Password);
            if (client.IsAuthenticated)
            {
                client.LocalDomain = emailSettings.LocalDomain;
                await client.SendAsync(message);
            }
            else
            {
                client.Disconnect(true);
                return false;
            }
        }
        catch (Exception ex)
        {
            client.Disconnect(true);
            logger.LogError(ex, "Error sending email: {ex.Message}, Inner: {ex.InnerException}", ex.Message, ex.InnerException);
        }
        finally
        {
            await client.DisconnectAsync(true);
        }

        return true;
    }

    private string GetEmailTemplate(string templateName)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // 1. Try your current guess
        var resourceName = $"Application.Services.Email.Templates.{templateName}";

        using (Stream stream = assembly.GetManifestResourceStream(resourceName))
        {
            if (stream == null)
            {
                // 2. THIS IS THE FIX: Get a list of all actual names found in the DLL
                var existingResources = string.Join(", ", assembly.GetManifestResourceNames());

                // Throw the list in the error so you can copy-paste the correct one
                throw new FileNotFoundException($"Could not find '{resourceName}'. \n\nAvailable Resources: {existingResources}");
            }

            using (StreamReader reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }
    }

    private Stream GetEmbeddedResourceStream(string resourceFileName)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = $"Application.Services.Email.Templates.{resourceFileName}";
        var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
            throw new FileNotFoundException($"Resource '{resourceName}' not found.");
        return stream;
    }
}
