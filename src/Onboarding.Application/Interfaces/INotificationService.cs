using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    public interface INotificationService
    {
        // Used in SubmitApplicationHandler
        Task SendApplicationSubmissionConfirmation(Guid applicationId, string recipientEmail, string recipientName);

        // Used later in Interview handlers
        Task SendInterviewScheduledNotification(string recipientEmail, DateTime scheduledTime, string meetingLink);

        // Used later in Decision handlers
        Task SendOfferExtensionNotification(string recipientEmail, string applicantName);
    }
}