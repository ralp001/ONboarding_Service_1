namespace Onboarding.Domain.Enums
{
    public enum AdmissionApplicationStatus
    {
        PendingSubmission = 0, 
        Submitted = 1,         
        DocumentVerification = 2, 
        ReadyForInterview = 3,    
        InterviewScheduled = 4,   
        AwaitingDecision = 5,     
        OfferExtended = 6,       
        OfferAccepted = 7,        
        OfferDeclined = 8,       
        Rejected = 9              
    }
}