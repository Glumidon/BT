namespace BloomTalent.Application.Core.Interfaces.TinyMediator
{
    /// <summary>
    /// Marker interface for a Command (an action that changes the system state).
    /// </summary>
    public interface ICommand { }

    /// <summary>
    /// Marker interface for a Command (an action that changes the system state) that returns a specific value.
    /// </summary>
    /// <typeparam name="TResponse">The type of the expected response value (contained within <see cref="Result{TResponse}"/>).</typeparam>
    public interface ICommand<TResponse> : ICommand { }
}
