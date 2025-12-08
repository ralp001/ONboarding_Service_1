using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.Interviews.Commands
{
    public class ScheduleInterviewCommandHandler : IRequestHandler<ScheduleInterviewCommand, Guid>
    {
        private readonly IInterviewRepository _interviewRepository;
        private readonly IAdmissionApplicationRepository _applicationRepository;
        private readonly IStaffProfileRepository _staffRepository;
        private readonly IVideoConferenceService _videoService;
        private readonly INotificationService _notificationService;

        public ScheduleInterviewCommandHandler(
            IInterviewRepository interviewRepository,
            IAdmissionApplicationRepository applicationRepository,
            IStaffProfileRepository staffRepository,
            IVideoConferenceService videoService,
            INotificationService notificationService)
        {
            _interviewRepository = interviewRepository;
            _applicationRepository = applicationRepository;
            _staffRepository = staffRepository;
            _videoService = videoService;
            _notificationService = notificationService;
        }

        public async Task<Guid> Handle(ScheduleInterviewCommand request, CancellationToken cancellationToken)
        {
            // 1. Authorization and Existence Checks (Staff and Application)
            var staff = await _staffRepository.GetByIdAsync(request.StaffId);
            if (staff == null)
            {
                throw new Exception("Unauthorized: Interviewer staff ID not found.");
            }

            var application = await _applicationRepository.GetByIdAsync(request.ApplicationId);
            if (application == null)
            {
                throw new Exception($"Application ID {request.ApplicationId} not found.");
            }

            // 2. Workflow State Check (Business Rule)
            if (application.Status != AdmissionApplicationStatus.ReadyForInterview)
            {
                throw new Exception($"Application status must be 'ReadyForInterview' to schedule. Current status: {application.Status}.");
            }

            // Check for existing interview record
            if (await _interviewRepository.GetByApplicationIdAsync(request.ApplicationId) != null)
            {
                throw new Exception("An interview has already been scheduled for this application.");
            }

            // 3. External Service Integration: Create Meeting Link
            DateTime endTime = request.ScheduledTime.AddMinutes(request.DurationMinutes);
            string meetingLink = await _videoService.CreateScheduledMeetingAsync(request.ScheduledTime, endTime);

            // 4. Create the Interview Entity
            var interview = new Interview
            {
                AdmissionApplicationId = request.ApplicationId,
                ScheduledTime = request.ScheduledTime,
                MeetingLink = meetingLink,
                InterviewerStaffId = request.StaffId,
            };

            interview = await _interviewRepository.AddAsync(interview);

            // 5. Update Application Status (Workflow Progression)
            application.Status = AdmissionApplicationStatus.InterviewScheduled;
            await _applicationRepository.UpdateAsync(application);

            // 6. Notification
            // NOTE: We need to look up the parent's email, which we can assume we get from the ParentGuardianRepository
            // This is a placeholder for getting the email, assuming we can get the ParentGuardian's email via the application's ParentGuardianId
            // var parentEmail = (await _parentRepository.GetByIdAsync(new Guid(application.ParentGuardianId)))?.Email;

            // For now, we use a placeholder notification call
            await _notificationService.SendInterviewScheduledNotification(
                "parent@example.com", // Placeholder email
                request.ScheduledTime,
                meetingLink);

            return interview.Id;
        }
    }
}