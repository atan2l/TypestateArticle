using TypestateArticle.Entities.States.ServiceRequestImpl;
using TypestateArticle.Enums;
using TypestateArticle.Interfaces;

namespace TypestateArticle.Entities;

public class ServiceRequest
{
    public ServiceRequest()
    {
        ServiceRequestEvents = [];
        StateTransition(ServiceRequestStates.New);
    }

    public Guid                      Id                   { get; set; }
    public List<ServiceRequestEvent> ServiceRequestEvents { get; }
    public Technician?               Technician           { get; internal set; }
    public ServiceRequestStates      CurrentState         { get; private set; }


    public ITypeState<ServiceRequest> StateMachine => CurrentState switch
    {
        ServiceRequestStates.New                  => new NewState(this),
        ServiceRequestStates.TechnicianAssigned   => new AssignedTechnicianState(this),
        ServiceRequestStates.TechnicianUnassigned => new UnassignedTechnicianState(this),
        ServiceRequestStates.InProgress           => new InProgressState(this),
        ServiceRequestStates.Suspended            => new SuspendedState(this),
        ServiceRequestStates.Closed               => new ClosedState(this),
        _                                         => throw new ArgumentOutOfRangeException()
    };

    internal void StateTransition(ServiceRequestStates state)
    {
        CurrentState = state;
        ServiceRequestEvents.Add(
            new ServiceRequestEvent
            {
                DateTime = DateTime.Now, RecordedState = state
            }
        );
    }
}
