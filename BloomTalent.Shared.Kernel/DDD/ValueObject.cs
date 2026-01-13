namespace BloomTalent.Shared.Kernel.DDD;

/// <summary>
/// Abstract base class for Domain-Driven Design Value Objects.
/// Ensures value-based equality and encourages immutability.
/// </summary>
public abstract class ValueObject
{
    /// <summary>
    /// Retrieves the components that define the value object's equality.
    /// Must be overridden by derived classes to list all properties relevant for equality comparison.
    /// </summary>
    /// <returns>An enumerable of objects (properties) that define the value.</returns>
    protected abstract IEnumerable<object> GetEqualityComponents();

    /// <inheritdoc/>
    public override bool Equals(object? obj)
    {
        if (obj is null || obj.GetType() != GetType())
        {
            return false;
        }

        ValueObject? other = (ValueObject)obj;
        // Compares all equality components
        return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        // Simple hash code combination for value equality based on components
        return GetEqualityComponents()
            .Aggregate(1, (current, obj) => HashCode.Combine(current, obj?.GetHashCode() ?? 0));
    }

    /// <summary>
    /// Overloads the equality operator (==) for easy comparison.
    /// </summary>
    public static bool operator == (ValueObject? left, ValueObject? right)
    {
        if (left is null && right is null) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    /// <summary>
    /// Overloads the inequality operator (!=) for easy comparison.
    /// </summary>
    public static bool operator != (ValueObject? left, ValueObject? right)
    {
        return !(left == right);
    }
}