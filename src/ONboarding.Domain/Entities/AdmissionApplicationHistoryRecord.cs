using Onboarding.Domain.Enums; // Assuming you use enums for Status/Action types
using ONboarding.Domain.Common;
using System;

namespace Onboarding.Domain.Entities
{
    /// <summary>
    /// Represents an immutable audit record for a change or event that occurred on an Admission Application.
    /// </summary>
    public class AdmissionApplicationHistoryRecord : BaseEntity // Assuming you have a BaseEntity with an Id
    {
        // Primary Key (inherited from BaseEntity)

        /// <summary>
        /// Foreign key to the AdmissionApplication this record belongs to.
        /// </summary>
        public Guid ApplicationId { get; set; }

        /// <summary>
        /// The timestamp when the event occurred.
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// A description or type of action that took place (e.g., "DOCUMENT_VERIFIED", "OFFER_ACCEPTED").
        /// </summary>
        public string ActionDescription { get; set; }

        /// <summary>
        /// The status of the application *after* this action was completed.
        /// </summary>
        public AdmissionApplicationStatus NewStatus { get; set; }

        /// <summary>
        /// Identifier for the user who performed the action (e.g., StaffId, ParentId, or "System").
        /// </summary>
        public string PerformedBy { get; set; }
    }
}