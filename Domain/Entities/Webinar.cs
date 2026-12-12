using System;
using Domain.Primitives;

namespace Domain.Entities;

public sealed class Webinar : Entity
{
    public const int NameMaxLength = 100;

    public Webinar(Guid id, string name, DateTime scheduledOn)
        : base(id)
    {
        Name = name;
        ScheduledOn = scheduledOn;
    }

    private Webinar()
    {
    }

    public string Name { get; private set; }

    public DateTime ScheduledOn { get; private set; }
}