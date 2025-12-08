using MediatR;
using System;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    
    public class PayDepositCommand : IRequest<string> // IRequest<string> indicates the handler returns a URL string
    {
        public Guid ApplicationId { get; set; }

        
        public PayDepositCommand WithApplicationId(Guid id)
        {
            this.ApplicationId = id;
            return this;
        }

        // You might add properties here later for things like Amount if needed, 
        // but often the Financial Service determines the required amount based on the ApplicationId.
    }
}