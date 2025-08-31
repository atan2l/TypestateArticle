using TypestateArticle.Interfaces;

namespace TypestateArticle.Entities.States.ServiceRequestImpl.Interfaces;

public interface IInProgressState : ITypeState<ServiceRequest>
{
    /// <summary>
    ///     Closes the service request.
    /// </summary>
    /// <returns></returns>
    IClosedState Close();

    /// <summary>
    ///     Suspends work on the service request.
    /// </summary>
    /// <returns></returns>
    ISuspendedState Suspend();
}
