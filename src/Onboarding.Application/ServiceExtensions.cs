using Microsoft.Extensions.DependencyInjection;
using MediatR;
using System.Reflection;
using Onboarding.Application.Behaviors;
using FluentValidation;

namespace Onboarding.Application
{
    public static class ServiceExtensions
    {
        public static void AddApplicationLayer(this IServiceCollection services)
        {
            // Register MediatR:
            // This scans the current assembly (Onboarding.Application) for all 
            // IRequestHandler implementations (our Commands and Queries) and registers them.
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // 2. Registers the ValidationBehavior to run before every handler
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        }
        // Note: Validators (for FluentValidation) would also be registered here in a complete system.
    }
    }
