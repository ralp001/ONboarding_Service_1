using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Onboarding.Application.Interfaces;
using Onboarding.Infrastructure.Mocks;
using Onboarding.Infrastructure.Persistence;
using Onboarding.Infrastructure.Persistence.Repositories;
using Onboarding.Infrastructure.Services;
using ONboarding.Infrastructure.Persistence.Repositories;

namespace Onboarding.Infrastructure
{
    public static class ServiceExtensions
    {
        public static void AddInfrastructureLayer(this IServiceCollection services, IConfiguration configuration)
        {
            // --- A. Database Registration (EF Core) ---

            // Register the DbContext
            services.AddDbContext<OnboardingDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("OnboardingConnectionString")));

            // Register the IOnboardingDbContext interface with the concrete DbContext
            services.AddScoped<IOnboardingDbContext, OnboardingDbContext>();

            // --- B. Repository Registrations (Data Persistence) ---

            // Register the generic repository
            services.AddScoped(typeof(IAsyncRepository<>), typeof(AsyncRepository<>));

            // Register all specialized repositories (scoped to the request lifetime)
            services.AddScoped<IParentGuardianRepository, ParentGuardianRepository>();
            services.AddScoped<IStaffProfileRepository, StaffProfileRepository>();
            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<IAdmissionApplicationRepository, AdmissionApplicationRepository>();
            services.AddScoped<IDocumentRepository, DocumentRepository>();
            services.AddScoped<IInterviewRepository, InterviewRepository>();
            services.AddScoped<IStudentParentLinkRepository, StudentParentLinkRepository>();
            services.AddScoped<IEventPublisher, MockEventPublisher>();
            services.AddScoped<IAdmissionApplicationHistoryRepository, ApplicationHistoryRepository>();

            // --- C. Service Registrations (External Integration) ---

            // Register external service implementations as scoped or transient
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IVideoConferenceService, VideoConferenceService>();
        }
    }
}