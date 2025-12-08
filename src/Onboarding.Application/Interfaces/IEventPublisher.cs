using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    /// <summary>
    /// Contract for publishing domain events to the external message bus.
    /// </summary>
    public interface IEventPublisher
    {
        
        Task Publish<TEvent>(TEvent eventMessage) where TEvent : class;
    }
}