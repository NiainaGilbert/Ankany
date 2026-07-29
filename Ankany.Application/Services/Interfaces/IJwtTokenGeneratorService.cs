// Ankany.Application/Interfaces/IJwtTokenGenerator.cs
using Ankany.Application.Entities;

namespace Ankany.Application.Services.Interfaces;

public interface IJwtTokenGeneratorService
{
    Task<string> GenerateTokenAsync(ApplicationUser user);
}