using MediatR;
using Onboarding.Application.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;
using BCrypt.Net; // NEW: For secure password verification
using System.Security.Cryptography; // REMOVE if not needed elsewhere
using System.Text; // REMOVE if not needed elsewhere

namespace Onboarding.Application.Features.Students.Commands
{
    // Ensure LoginStudentCommand has a string property named StudentId (as input is usually string)
    public class LoginStudentCommandHandler : IRequestHandler<LoginStudentCommand, Guid>
    {
        private readonly IStudentRepository _studentRepository;

        public LoginStudentCommandHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<Guid> Handle(LoginStudentCommand request, CancellationToken cancellationToken)
        {
            // 1. Convert the input StudentId (string) to a Guid for the repository method
            if (!Guid.TryParse(request.StudentId, out Guid studentGuid))
            {
                // Input is not even a valid GUID format
                throw new Exception("Invalid Student ID or password.");
            }

            // 2. Find the student by their unique StudentId (now a Guid)
            var student = await _studentRepository.GetByStudentIdAsync(studentGuid); // FIX: Passing Guid

            if (student == null)
            {
                // Vague exception for security
                throw new Exception("Invalid Student ID or password.");
            }

            // 3. SECURELY VERIFY PASSWORD using BCrypt.Net
            // BCrypt.Verify compares the plain-text password (request.Password) against the hash
            // (student.PasswordHash) and handles the salting and stretching automatically.
            if (!BCrypt.Net.BCrypt.Verify(request.Password, student.PasswordHash))
            {
                // Verification failed
                throw new Exception("Invalid Student ID or password.");
            }

            // Success: Student is authenticated. Returns the Student's unique GUID Id.
            return student.Id;
        }
    }
}