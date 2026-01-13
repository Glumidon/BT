namespace BloomTalent.Shared.Kernel.DDD;

/// <summary>
/// Abstract base class for Domain-Driven Design Entities.
/// Ensures identity is based on a unique Id property.
/// </summary>
public abstract class Entity
{
    /// <summary>
    /// Gets the unique identifier for the entity. Guid is used for decoupled modules.
    /// </summary>
    public Guid Id { get; protected set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Entity"/> class with a new unique identifier.
    /// </summary>
    protected Entity() => Id = Guid.NewGuid();

    /// <summary>
    /// Initializes a new instance of the <see cref="Entity"/> class with a specific identifier.
    /// (Used for persistence materialization or specific identity setup).
    /// </summary>
    /// <param name="id">The unique identifier.</param>
    protected Entity(Guid id) => Id = id;

    /// <inheritdoc/>
    public override bool Equals(object? obj)
    {
        if (obj is not Entity other) return false;
        if (ReferenceEquals(this, other)) return true;

        // Entities are considered equal only if their IDs are equal and non-empty
        if (Id == Guid.Empty || other.Id == Guid.Empty) return false;

        return Id.Equals(other.Id);
    }

    /// <inheritdoc/>
    public override int GetHashCode() => Id.GetHashCode() * 37;

    /// <summary>
    /// Overloads the equality operator (==) based on entity Id.
    /// </summary>
    public static bool operator == (Entity? left, Entity? right) => left?.Equals(right) ?? ReferenceEquals(right, null);

    /// <summary>
    /// Overloads the inequality operator (!=) based on entity Id.
    /// </summary>
    public static bool operator != (Entity? left, Entity? right) => !(left == right);
}