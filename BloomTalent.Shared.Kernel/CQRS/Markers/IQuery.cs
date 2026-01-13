namespace BloomTalent.Shared.Kernel.CQRS;

/// <summary>
/// Defines a marker interface for a query, representing a request to retrieve data 
/// without modifying the system's state (Read-side of CQRS).
/// </summary>
/// <typeparam name="TResult">The expected data transfer object (DTO) or result of the query.</typeparam>
public interface IQuery<out TResult>
{
}