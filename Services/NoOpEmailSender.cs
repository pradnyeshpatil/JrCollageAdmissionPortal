using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace JuniorCollegeAdmissionSystem.Services
{
    public class NoOpEmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage) => Task.CompletedTask;
    }
}
