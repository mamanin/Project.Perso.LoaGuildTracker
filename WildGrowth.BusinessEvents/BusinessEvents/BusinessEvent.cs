using System.Text.Json.Serialization;

namespace WildGrowth.BusinessEvents.BusinessEvents;

public abstract record BusinessEvent
{
    protected BusinessEvent()
    {
        Id = Guid.NewGuid();
        CreationDate = DateTime.UtcNow;
    }

    [JsonInclude]
    public abstract string EventName { get; }

    [JsonInclude]
    public Guid Id { get; private init; }

    [JsonInclude]
    public DateTime CreationDate { get; private init; }
}