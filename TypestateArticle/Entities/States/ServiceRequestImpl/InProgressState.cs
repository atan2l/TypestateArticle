using TypestateArticle.Entities.States.ServiceRequestImpl.Interfaces;
using TypestateArticle.Enums;

namespace TypestateArticle.Entities.States.ServiceRequestImpl;

internal class InProgressState : IInProgressState
{
    public InProgressState(ServiceRequest serviceRequest)
    {
        Instance = serviceRequest;
        if (!CheckValidState())
        {
            throw new ArgumentException(
                "This state cannot be created for the given ServiceRequest instance.",
                nameof(serviceRequest)
            );
        }
    }

    public ServiceRequest Instance { get; }

    public bool CheckValidState() => Instance.CurrentState == ServiceRequestStates.InProgress;

    public IClosedState Close()
    {
        if (!CheckValidState())
        {
            throw new InvalidOperationException();
        }

        Instance.StateTransition(ServiceRequestStates.Closed);
        return new ClosedState(Instance);
    }

    public ISuspendedState Suspend()
    {
        if (!CheckValidState())
        {
            throw new InvalidOperationException();
        }

        Instance.StateTransition(ServiceRequestStates.Suspended);
        return new SuspendedState(Instance);
    }
}
