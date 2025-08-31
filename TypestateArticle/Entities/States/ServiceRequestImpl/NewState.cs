using TypestateArticle.Entities.States.ServiceRequestImpl.Interfaces;
using TypestateArticle.Enums;

namespace TypestateArticle.Entities.States.ServiceRequestImpl;

internal class NewState : INewState
{
    public NewState(ServiceRequest serviceRequest)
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

    public bool CheckValidState() => Instance.CurrentState == ServiceRequestStates.New;

    public IAssignedTechnicianState AssignTechnician(Technician technician)
    {
        if (!CheckValidState())
        {
            throw new InvalidOperationException();
        }

        Instance.Technician = technician;
        Instance.StateTransition(ServiceRequestStates.TechnicianAssigned);
        return new AssignedTechnicianState(Instance);
    }
}
