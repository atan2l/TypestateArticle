using TypestateArticle.Entities.States.ServiceRequestImpl.Interfaces;
using TypestateArticle.Enums;

namespace TypestateArticle.Entities.States.ServiceRequestImpl;

internal class ClosedState : IClosedState
{
    public ClosedState(ServiceRequest serviceRequest)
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

    public bool CheckValidState() => Instance.CurrentState == ServiceRequestStates.Closed;
}
