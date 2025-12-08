using Onboarding.Application.Interfaces;
using System;
using System.Threading.Tasks;

namespace Onboarding.Infrastructure.Services
{
    // Placeholder implementation for external notification (Email/SMS)
    public class NotificationService : INotificationService
    {
        public Task SendApplicationSubmissionConfirmation(Guid applicationId, string recipientEmail, string recipientName)
        {
            Console.WriteLine($"[NOTIFICATION SERVICE] SUCCESS: Sent submission confirmation to {recipientName} ({recipientEmail}). Application ID: {applicationId}");
            return Task.CompletedTask;
        }

        public Task SendInterviewScheduledNotification(string recipientEmail, DateTime scheduledTime, string meetingLink)
        {
            Console.WriteLine($"[NOTIFICATION SERVICE] SUCCESS: Sent interview schedule to {recipientEmail}. Time: {scheduledTime}. Link: {meetingLink}");
            return Task.CompletedTask;
        }

        public Task SendOfferExtensionNotification(string recipientEmail, string applicantName)
        {
            Console.WriteLine($"[NOTIFICATION SERVICE] SUCCESS: Sent Offer Extended notification to parent of {applicantName} at {recipientEmail}.");
            return Task.CompletedTask;
        }

        // Note: A real implementation would integrate an email API (e.g., SendGrid, Mailgun) or an SMS gateway here.
    }
}