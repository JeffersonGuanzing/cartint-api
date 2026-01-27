using cartint_api.Models.Classes.Helpers.Email;
using FluentEmail.Core;

namespace cartint_api.Services.Auxillary.Helpers;

public class EmailService(IFluentEmailFactory fluentEmailFactory)
{
    public async Task SendEmailUpdate(string target, string toName, string subject, string content)
    {
        try
        {
            var templatePath = "Templates/Email/GenericUpdateEmail.liquid";

            var model = new EmailModel
            {
                toName = toName,
                subject = subject,
                content = content
            };

            var mail = await fluentEmailFactory
                .Create()
                .To(target)
                .Subject(subject)
                .UsingTemplateFromFile(templatePath, model)
                .SendAsync();

            Console.WriteLine("Email sent successfully.");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Failed to send email: {e}");
            throw;
        }
    }
}