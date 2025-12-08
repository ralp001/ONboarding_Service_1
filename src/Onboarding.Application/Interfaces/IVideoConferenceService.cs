using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    // Abstraction for Daily.co or any other video meeting platform
    public interface IVideoConferenceService
    {
        // Creates a unique, time-bound meeting room URL
        Task<string> CreateScheduledMeetingAsync(DateTime startTime, DateTime endTime);
    }
}