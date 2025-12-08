namespace Onboarding.Application.Interfaces
{
    public interface ITokenService
    {
        // Generates a token containing the user's ID, email, and roles.
        string GenerateToken(Guid userId, string email, string role);
    }
}