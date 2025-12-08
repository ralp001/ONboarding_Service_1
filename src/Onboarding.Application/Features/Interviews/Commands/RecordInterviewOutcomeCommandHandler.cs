using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Onboarding.Application.Features.Interviews.Commands
{
    public class RecordInterviewOutcomeCommandHandler : IRequestHandler<RecordInterviewOutcomeCommand, Unit>
    {
        private readonly IInterviewRepository _interviewRepository;
        private readonly IAdmissionApplicationRepository _applicationRepository;
        private readonly IStaffProfileRepository _staffRepository;

        public RecordInterviewOutcomeCommandHandler(
            IInterviewRepository interviewRepository,
            IAdmissionApplicationRepository applicationRepository,
            IStaffProfileRepository staffRepository)
        {
            _interviewRepository = interviewRepository;
            _applicationRepository = applicationRepository;
            _staffRepository = staffRepository;
        }

        public async Task<Unit> Handle(RecordInterviewOutcomeCommand request, CancellationToken cancellationToken)
        {
            // 1. Authorization and Existence Checks (Staff and Interview)

            // Ensure the staff member exists and has the authority to record outcomes
            var staff = await _staffRepository.GetByIdAsync(request.StaffId);
            if (staff == null)
            {
                throw new Exception("Unauthorized: Staff ID not found.");
            }

            // Retrieve the specific interview record
            var interview = await _interviewRepository.GetByIdAsync(request.InterviewId);
            if (interview == null)
            {
                throw new Exception($"Interview with ID {request.InterviewId} not found.");
            }

            // 2. Business Rule: Prevent re-recording the outcome
            if (interview.Outcome.HasValue)
            {
                throw new Exception("Interview outcome has already been recorded and cannot be changed.");
            }

            // 3. Update Interview Entity
            interview.Outcome = request.Outcome;
            interview.OutcomeRecordedDate = DateTime.UtcNow;
            interview.Notes = request.Notes;

            await _interviewRepository.UpdateAsync(interview);

            // 4. Workflow Progression Check (CRITICAL LOGIC)

            // Retrieve the main application aggregate
            var application = await _applicationRepository.GetByIdAsync(interview.AdmissionApplicationId);

            if (application != null)
            {
                // Check if the application is still scheduled (it should be)
                if (application.Status == AdmissionApplicationStatus.InterviewScheduled)
                {
                    // Transition the main application status to the next stage: Awaiting Decision
                    application.Status = AdmissionApplicationStatus.AwaitingDecision;
                    await _applicationRepository.UpdateAsync(application);
                }
            }

            return Unit.Value; // Successful action
        }
    }
}