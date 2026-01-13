namespace BloomTalent.Application.Core.Interfaces.TinyMediator
{
    /// <summary>
    /// Marker interface for a Query (a request that retrieves data without changing the system state).
    /// The TResponse indicates the type of data returned.
    /// </summary>
    public interface IQuery<out TResponse> { }
}
