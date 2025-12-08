using System;

namespace Onboarding.Application.Features.Students.Events
{
    /// <summary>
    /// Event fired when an accepted application is finalized and a new Student entity is created.
    /// This signals the Academic Service to create a corresponding student record.
    /// </summary>
    public class StudentEnrolledEvent
    {
        public Guid StudentId { get; set; }
        public Guid StudentExternalId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Guid ParentGuardianId { get; set; }
        public string AssignedClass { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
    }
}