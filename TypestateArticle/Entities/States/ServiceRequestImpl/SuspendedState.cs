using TypestateArticle.Entities.States.ServiceRequestImpl.Interfaces;
using TypestateArticle.Enums;

namespace TypestateArticle.Entities.States.ServiceRequestImpl;

internal class SuspendedState : ISuspendedState
{
    public SuspendedState(ServiceRequest serviceRequest)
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

    public bool CheckValidState() => Instance.CurrentState == ServiceRequestStates.Suspended;

    public IInProgressState ResumeWork()
    {
        if (!CheckValidState())
        {
            throw new InvalidOperationException();
        }

        Instance.StateTransition(ServiceRequestStates.InProgress);
        return new InProgressState(Instance);
    }

    public IUnassignedTechnicianState UnassignTechnician()
    {
        if (!CheckValidState())
        {
            throw new InvalidOperationException();
        }

        Instance.StateTransition(ServiceRequestStates.New);
        return new UnassignedTechnicianState(Instance);
    }
}
