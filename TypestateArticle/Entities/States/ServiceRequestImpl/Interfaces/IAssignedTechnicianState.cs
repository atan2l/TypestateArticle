using TypestateArticle.Interfaces;

namespace TypestateArticle.Entities.States.ServiceRequestImpl.Interfaces;

public interface IAssignedTechnicianState : ITypeState<ServiceRequest>
{
    /// <summary>
    ///     Starts work on the service request.
    /// </summary>
    /// <returns></returns>
    IInProgressState StartWork();
}
