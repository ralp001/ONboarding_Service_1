// Inside Onboarding.Infrastructure/Mocks/MockEventPublisher.cs
using Onboarding.Application.Interfaces;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Onboarding.Infrastructure.Mocks
{
    public class MockEventPublisher : IEventPublisher
    {
        private readonly ILogger<MockEventPublisher> _logger;

        public MockEventPublisher(ILogger<MockEventPublisher> logger)
        {
            _logger = logger;
        }

        public Task Publish<TEvent>(TEvent eventMessage) where TEvent : class
        {
            _logger.LogInformation("--- MOCK EVENT PUBLISHED --- Type: {EventType}, Payload: {@Payload}",
                                   typeof(TEvent).Name, eventMessage);
            return Task.CompletedTask; // Immediately returns, simulates success
        }
    }
}