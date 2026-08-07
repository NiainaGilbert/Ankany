using Ankany.Application.Services.Interfaces;

namespace Ankany.Client.Services;

public class ClientCurrentUserService : ICurrentUserService
{
    public Guid? UserId { get; private set; }
    public string? Email { get; private set; }
    public bool IsAuthenticated => UserId.HasValue;

    public void SetCurrentUser(Guid userId, string? email)
    {
        UserId = userId;
        Email = email;
    }
}
