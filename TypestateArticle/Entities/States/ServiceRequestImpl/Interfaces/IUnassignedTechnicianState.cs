using TypestateArticle.Interfaces;

namespace TypestateArticle.Entities.States.ServiceRequestImpl.Interfaces;

public interface IUnassignedTechnicianState : ITypeState<ServiceRequest>
{
    /// <summary>
    ///     Assigns a technician to the service request.
    /// </summary>
    /// <param name="technician"></param>
    /// <returns></returns>
    IAssignedTechnicianState AssignTechnician(Technician technician);
}
