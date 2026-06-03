using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace CareerHub.Services
{
    public class EmailService
    {
        public static async Task SendVisitorNotificationAsync()
        {
            try
            {
                using (var client = new SmtpClient("mail.prosearch.co.za", 587))
                {
                    // If your server supports/requires SSL/TLS on port 587, EnableSsl = true.
                    // Often port 587 requires TLS.
                    client.EnableSsl = false; // "uses port 587 or 25 for non SSL encryption"
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential("support@prosearch.co.za", "Z6%PMTSWEdatcs");

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress("support@prosearch.co.za", "ProSearch System"),
                        Subject = "ProSearch - New Site Visitor",
                        Body = $"A new visitor has just arrived on the ProSearch platform at {DateTime.Now}.",
                        IsBodyHtml = false,
                    };
                    
                    mailMessage.To.Add("enkwinika@gmail.com");

                    await client.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                // Log exception if necessary, but don't crash the session start.
                System.Diagnostics.Debug.WriteLine($"Failed to send visitor email: {ex.Message}");
            }
        }

        public static async Task SendActivationEmailAsync(string toEmail, string activationLink)
        {
            try
            {
                using (var client = new SmtpClient("mail.prosearch.co.za", 587))
                {
                    client.EnableSsl = false;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential("support@prosearch.co.za", "Z6%PMTSWEdatcs");

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress("support@prosearch.co.za", "ProSearch"),
                        Subject = "Activate Your ProSearch Account",
                        Body = $@"<html>
<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 10px; background-color: #ffffff;'>
        <div style='text-align: center; margin-bottom: 20px;'>
            <h2 style='color: #2563eb;'>Welcome to ProSearch</h2>
        </div>
        <p>Hello,</p>
        <p>Thank you for registering on ProSearch, the premium talent discovery platform.</p>
        <p>To finalize your profile and set your password, please click the secure link below:</p>
        <div style='text-align: center; margin: 30px 0;'>
            <a href='{activationLink}' style='background-color: #2563eb; color: #ffffff; padding: 12px 24px; text-decoration: none; border-radius: 5px; font-weight: bold; display: inline-block;'>Activate Account</a>
        </div>
        <p style='font-size: 0.9em; color: #666;'>If the button above does not work, copy and paste the following URL into your browser:</p>
        <p style='font-size: 0.9em; word-break: break-all; color: #2563eb;'>{activationLink}</p>
        <hr style='border: none; border-top: 1px solid #e2e8f0; margin: 30px 0;' />
        <p style='font-size: 0.8em; color: #999; text-align: center;'>This is an automated email, please do not reply directly to this message.</p>
    </div>
</body>
</html>",
                        IsBodyHtml = true,
                    };

                    mailMessage.To.Add(toEmail);

                    await client.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to send activation email: {ex.Message}");
            }
        }

        public static async Task SendShareProfileEmailAsync(string toEmail, string candidateName, byte[] pdfBytes, string pdfFileName)
        {
            try
            {
                using (var client = new SmtpClient("mail.prosearch.co.za", 587))
                {
                    client.EnableSsl = false;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential("support@prosearch.co.za", "Z6%PMTSWEdatcs");

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress("support@prosearch.co.za", "ProSearch"),
                        Subject = $"{candidateName}'s Career Profile CV via ProSearch",
                        Body = $@"<html>
<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 10px; background-color: #ffffff;'>
        <div style='text-align: center; margin-bottom: 20px;'>
            <h2 style='color: #2563eb;'>ProSearch Talent Profile</h2>
        </div>
        <p>Hello,</p>
        <p><strong>{candidateName}</strong> has shared their professional CV / Career Profile with you via the ProSearch platform.</p>
        <p>You can find the attached PDF containing their full skills inventory, qualification details, location, and work preferences.</p>
        <p>Best regards,<br/>The ProSearch Team</p>
        <hr style='border: none; border-top: 1px solid #e2e8f0; margin: 30px 0;' />
        <p style='font-size: 0.8em; color: #999; text-align: center;'>This is an automated email, please do not reply directly to this message.</p>
    </div>
</body>
</html>",
                        IsBodyHtml = true,
                    };

                    mailMessage.To.Add(toEmail);

                    var stream = new System.IO.MemoryStream(pdfBytes);
                    var attachment = new Attachment(stream, pdfFileName, "application/pdf");
                    mailMessage.Attachments.Add(attachment);

                    await client.SendMailAsync(mailMessage);

                    attachment.Dispose();
                    stream.Dispose();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to send shared profile email: {ex.Message}");
                throw;
            }
        }

        public static async Task SendRegistrationAlertEmailAsync(string registeredEmail, string role, string name = null)
        {
            try
            {
                using (var client = new SmtpClient("mail.prosearch.co.za", 587))
                {
                    client.EnableSsl = false;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential("support@prosearch.co.za", "Z6%PMTSWEdatcs");

                    var details = string.IsNullOrEmpty(name) ? "" : $" ({name})";
                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress("support@prosearch.co.za", "ProSearch System"),
                        Subject = $"New User Registration Alert: {role}",
                        Body = $@"<html>
<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 10px; background-color: #ffffff;'>
        <div style='text-align: center; margin-bottom: 20px;'>
            <h2 style='color: #2563eb;'>New Registration Alert</h2>
        </div>
        <p>Hello Admin,</p>
        <p>A new user has registered on the ProSearch platform:</p>
        <ul>
            <li><strong>Email/Username:</strong> {registeredEmail}</li>
            <li><strong>Role:</strong> {role}{details}</li>
            <li><strong>Registration Date:</strong> {DateTime.Now}</li>
        </ul>
        <p>Please review and approve their account if necessary.</p>
        <div style='text-align: center; margin: 30px 0;'>
            <a href='https://prosearch.co.za/Admin/Dashboard' style='background-color: #2563eb; color: #ffffff; padding: 12px 24px; text-decoration: none; border-radius: 5px; font-weight: bold; display: inline-block;'>Go to Admin Dashboard</a>
        </div>
        <hr style='border: none; border-top: 1px solid #e2e8f0; margin: 30px 0;' />
        <p style='font-size: 0.8em; color: #999; text-align: center;'>This is an automated system alert.</p>
    </div>
</body>
</html>",
                        IsBodyHtml = true,
                    };

                    mailMessage.To.Add("enkwinika@gmail.com");

                    await client.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to send registration alert email: {ex.Message}");
            }
        }

        public static async Task SendContactFormEmailAsync(string name, string email, string subject, string message)
        {
            try
            {
                using (var client = new SmtpClient("mail.prosearch.co.za", 587))
                {
                    client.EnableSsl = false;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential("support@prosearch.co.za", "Z6%PMTSWEdatcs");

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress("support@prosearch.co.za", "ProSearch Contact Form"),
                        Subject = $"Contact Form Submission: {subject}",
                        Body = $@"<html>
<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 10px; background-color: #ffffff;'>
        <div style='text-align: center; margin-bottom: 20px;'>
            <h2 style='color: #2563eb;'>New Contact Form Submission</h2>
        </div>
        <p>You have received a new contact form submission on ProSearch:</p>
        <hr style='border: none; border-top: 1px solid #e2e8f0; margin: 20px 0;' />
        <p><strong>Name:</strong> {name}</p>
        <p><strong>Email:</strong> {email}</p>
        <p><strong>Subject:</strong> {subject}</p>
        <p><strong>Message:</strong></p>
        <div style='background-color: #f8fafc; padding: 15px; border-radius: 5px; border-left: 4px solid #2563eb; white-space: pre-wrap;'>{message}</div>
        <hr style='border: none; border-top: 1px solid #e2e8f0; margin: 20px 0;' />
        <p style='font-size: 0.85em; color: #64748b;'>Submitted on {DateTime.Now}</p>
    </div>
</body>
</html>",
                        IsBodyHtml = true,
                    };

                    mailMessage.To.Add("enkwinika@gmail.com");
                    mailMessage.ReplyToList.Add(new MailAddress(email, name));

                    await client.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to send contact form email: {ex.Message}");
                throw;
            }
        }
    }
}
