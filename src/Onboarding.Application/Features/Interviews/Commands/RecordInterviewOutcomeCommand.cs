using MediatR;
using Onboarding.Domain.Enums;
using System;

namespace Onboarding.Application.Features.Interviews.Commands
{
    public class RecordInterviewOutcomeCommand : IRequest<Unit>
    {
        public Guid StaffId { get; set; } // Staff ID (Audit)
        public Guid InterviewId { get; set; }
        public InterviewOutcome Outcome { get; set; }
        public string? Notes { get; set; }
    }
}