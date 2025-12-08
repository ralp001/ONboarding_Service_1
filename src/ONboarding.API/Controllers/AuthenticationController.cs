using MediatR;
using Microsoft.AspNetCore.Mvc;
using Onboarding.Application.Features.ParentGuardians.Commands;
using Onboarding.Application.Features.StaffProfiles.Commands;
using Onboarding.Application.Features.Students.Commands;
using System.Net.Mime;

namespace Onboarding.Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    [Produces(MediaTypeNames.Application.Json)]
    public class AuthenticationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthenticationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // -------------------------------------------------------------------
        // PARENT/GUARDIAN ENDPOINTS
        // -------------------------------------------------------------------

        /// <summary>
        /// Registers a new Parent/Guardian account.
        /// </summary>
        [HttpPost("register/parent")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<IActionResult> RegisterParent([FromBody] RegisterParentCommand command)
        {
            var parentId = await _mediator.Send(command);
            return CreatedAtAction(nameof(RegisterParent), new { id = parentId }, parentId);
        }

        /// <summary>
        /// Logs in an existing Parent/Guardian account.
        /// </summary>
        [HttpPost("login/parent")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)] // Return type is string (the token)
        public async Task<IActionResult> LoginParent([FromBody] LoginParentCommand command)
        {
            var token = await _mediator.Send(command);
            return Ok(new { Token = token }); // Return the token wrapped in a JSON object
        }

        // -------------------------------------------------------------------
        // STAFF ENDPOINT
        // -------------------------------------------------------------------

        /// <summary>
        /// Logs in a Staff/Admissions Officer account.
        /// </summary>
        [HttpPost("login/staff")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginStaff([FromBody] LoginStaffCommand command)
        {
            var staffId = await _mediator.Send(command);
            return Ok(staffId);
        }

        // -------------------------------------------------------------------
        // STUDENT ENDPOINT
        // -------------------------------------------------------------------

        /// <summary>
        /// Logs in an Enrolled Student account.
        /// </summary>
        [HttpPost("login/student")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginStudent([FromBody] LoginStudentCommand command)
        {
            var studentId = await _mediator.Send(command);
            return Ok(studentId);
        }
    }
}