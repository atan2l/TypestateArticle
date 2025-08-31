using TypestateArticle.Interfaces;

namespace TypestateArticle.Entities.States.ServiceRequestImpl.Interfaces;

public interface INewState : ITypeState<ServiceRequest>
{
    /// <summary>
    ///     Assigns a technician to the service request.
    /// </summary>
    /// <param name="technician"></param>
    IAssignedTechnicianState AssignTechnician(Technician technician);
}
