using TypestateArticle.Enums;

namespace TypestateArticle.Entities;

public class ServiceRequestEvent
{
    public Guid                 Id            { get; set; }
    public ServiceRequestStates RecordedState { get; set; }
    public DateTime             DateTime      { get; set; }

    public override string ToString()
    {
        return $"Id: {Id},\nState: {RecordedState},\nTime: {DateTime:yyyy-MM-dd HH:mm:ss}\n";
    }
}
