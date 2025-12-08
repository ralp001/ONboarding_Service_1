using MediatR;
using Microsoft.AspNetCore.Mvc;
using Onboarding.Application.Features.AdmissionApplications.Commands;
using Onboarding.Application.Features.AdmissionApplications.Queries;
using Onboarding.Application.Features.Documents.Commands;
using Onboarding.Application.Features.Interviews.Commands;
using System.Net.Mime;

namespace Onboarding.Api.Controllers
{
    [ApiController]
    [Route("api/v1/applications")]
    [Produces(MediaTypeNames.Application.Json)]
    public class ApplicationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ApplicationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

       
        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<IActionResult> SubmitApplication([FromBody] SubmitApplicationCommand command)
        {
            var applicationId = await _mediator.Send(command);
            return CreatedAtAction(nameof(SubmitApplication), new { id = applicationId }, applicationId);
        }

        // --- 2. PARENT: DOCUMENT STAGE ---

        /// <summary>
        /// Uploads a required document for an application. (Parent Action)
        /// </summary>
        [HttpPost("documents")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<IActionResult> UploadDocument([FromBody] UploadDocumentCommand command)
        {
            var documentId = await _mediator.Send(command);
            return CreatedAtAction(nameof(UploadDocument), new { id = documentId }, documentId);
        }

        // --- 3. STAFF: VERIFICATION STAGE ---

        /// <summary>
        /// Verifies or rejects a specific document. (Staff Action)
        /// </summary>
        [HttpPut("documents/verify")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> VerifyDocument([FromBody] VerifyDocumentCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }

        /// <summary>
        /// Schedules an interview for an application ready for review. (Staff Action)
        /// </summary>
        [HttpPost("interviews/schedule")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<IActionResult> ScheduleInterview([FromBody] ScheduleInterviewCommand command)
        {
            var interviewId = await _mediator.Send(command);
            return CreatedAtAction(nameof(ScheduleInterview), new { id = interviewId }, interviewId);
        }

        /// <summary>
        /// Records the outcome of a completed interview. (Staff Action)
        /// </summary>
        [HttpPut("interviews/outcome")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> RecordInterviewOutcome([FromBody] RecordInterviewOutcomeCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }

        // --- 4. STAFF: FINAL DECISION STAGE ---

        /// <summary>
        /// Extends an offer of admission after final review. (Staff Action)
        /// </summary>
        [HttpPost("{id}/extend-offer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ExtendOffer([FromRoute] Guid id, [FromBody] ExtendOfferCommand command)
        {
            // Ensure ID from route matches ID in command for security (if needed)
            if (id != command.ApplicationId) return BadRequest();

            await _mediator.Send(command);
            return Ok();
        }

        // --- 5. PARENT: OFFER ACCEPTANCE/REJECTION ---

        /// <summary>
        /// Parent accepts the offer of admission. (Parent Action)
        /// </summary>
        [HttpPut("{id}/accept")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> AcceptOffer([FromRoute] Guid id, [FromBody] AcceptOfferCommand command)
        {
            if (id != command.ApplicationId) return BadRequest();
            await _mediator.Send(command);
            return Ok();
        }

        /// <summary>
        /// Parent declines the offer of admission. (Parent Action)
        /// </summary>
        [HttpPut("{id}/decline")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeclineOffer([FromRoute] Guid id, [FromBody] DeclineOfferCommand command)
        {
            if (id != command.ApplicationId) return BadRequest();
            await _mediator.Send(command);
            return Ok();
        }

        // --- 6. QUERY (Read-Only) ---

        /// <summary>
        /// Retrieves the current status of an application. (Parent/Staff Action)
        /// </summary>
        [HttpGet("{id}/status")]
        [ProducesResponseType(typeof(ApplicationStatusDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetApplicationStatus([FromRoute] Guid id)
        {
            var query = new GetApplicationStatusQuery { ApplicationId = id };
            var status = await _mediator.Send(query);
            return Ok(status);
        }

        // NOTE: The FinalizeAdmissionCommand would typically be called internally 
        // after AcceptOfferCommand, not exposed directly via a public endpoint.

        [HttpPost("{id}/finalize")]
        // [Authorize(Roles = "Staff")] // Assumes role-based security
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // If not staff
        [ProducesResponseType(StatusCodes.Status409Conflict)] // If payment is missing
        public async Task<IActionResult> FinalizeAdmission(Guid id, [FromBody] FinalizeAdmissionCommand command)
        {
            // The command should carry assigned class/stream data
            command.ApplicationId = id;

            // Executes the command handler with the full logic
            var studentId = await _mediator.Send(command);

            return Ok(new { Message = "Admission finalized and student provisioned.", StudentId = studentId });
        }

        [HttpPost("{id}/pay-deposit")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PayDeposit(Guid id, [FromBody] PayDepositCommand command)
        {
            // The command handler would interact with IFinancialService to get a redirect URL
            // and potentially log the intent to pay.
            var paymentUrl = await _mediator.Send(command.WithApplicationId(id));

            // Returns a link that the client-side must navigate to
            return Ok(new { PaymentRedirectUrl = paymentUrl });
        }
        [HttpGet("{id}/history")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetApplicationHistory(Guid id)
        {
            // A new query handler would fetch detailed audit records related to the application ID
            var history = await _mediator.Send(new GetApplicationHistoryQuery { ApplicationId = id });

            return Ok(history);
        }
    }
}