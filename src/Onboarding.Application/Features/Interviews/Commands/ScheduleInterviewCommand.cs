using MediatR;


namespace Onboarding.Application.Features.Interviews.Commands
{
    public class ScheduleInterviewCommand : IRequest<Guid>
    {
        public Guid StaffId { get; set; } // Interviewer ID (Audit)
        public Guid ApplicationId { get; set; }
        public DateTime ScheduledTime { get; set; }
        public int DurationMinutes { get; set; } = 30;
    }
}