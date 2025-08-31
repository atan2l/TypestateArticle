// See https://aka.ms/new-console-template for more information

using TypestateArticle.Entities;
using TypestateArticle.Entities.States.ServiceRequestImpl.Interfaces;

Technician technician = new();
ServiceRequest serviceRequest = new();

switch (serviceRequest.StateMachine)
{
    case INewState ins:
        ins.AssignTechnician(technician).StartWork();
        break;
}

foreach (ServiceRequestEvent serviceRequestEvent in serviceRequest.ServiceRequestEvents)
{
    Console.WriteLine(serviceRequestEvent);
}
