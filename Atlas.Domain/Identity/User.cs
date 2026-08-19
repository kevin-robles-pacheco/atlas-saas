using Atlas.Domain.Common;

namespace Atlas.Domain.Identity;

/// <summary>
/// Identidad global para iniciar sesion. No es "el empleado de una empresa".
/// </summary>
public sealed class User : Entity
{
    private User()
    {
    }

    public User(string email, string fullName, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("El email es obligatorio.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("El hash de password es obligatorio.");

        Email = email.Trim().ToLowerInvariant();
        FullName = fullName.Trim();
        PasswordHash = passwordHash;
        Status = UserStatus.Active;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public string Email { get; private set; } = default!;
    public string FullName { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public UserStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public bool IsActive => Status == UserStatus.Active;

    public void Disable() => Status = UserStatus.Disabled;

    public void Enable() => Status = UserStatus.Active;

    public void ChangePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("El hash de password es obligatorio.");

        PasswordHash = passwordHash;
    }
}
