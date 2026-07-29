// Ankany.Application/Common/AuthResult.cs
namespace Ankany.Application.Common;

public class AuthResult
{
    public bool Succeeded { get; private set; }
    public string? UserId { get; private set; }

    public string? Token { get; private set; }
    public IEnumerable<string> Errors { get; private set; } = [];

    public static AuthResult Success(string userId, string token) =>
        new() { Succeeded = true, UserId = userId, Token = token };

    public static AuthResult Failure(params string[] errors) =>
        new() { Succeeded = false, Errors = errors };
}