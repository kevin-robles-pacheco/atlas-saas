namespace Atlas.Domain.Common;

/// <summary>
/// Base simple para entidades con identidad.
/// </summary>
public abstract class Entity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
}
