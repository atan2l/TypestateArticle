using TypestateArticle.Interfaces;

namespace TypestateArticle.Entities.States.ServiceRequestImpl.Interfaces;

public interface ISuspendedState : ITypeState<ServiceRequest>
{
    /// <summary>
    ///     Resumes work on the service request.
    /// </summary>
    /// <returns></returns>
    IInProgressState ResumeWork();

    /// <summary>
    ///     Unassigns the technician from the service request.
    /// </summary>
    /// <returns></returns>
    IUnassignedTechnicianState UnassignTechnician();
}
