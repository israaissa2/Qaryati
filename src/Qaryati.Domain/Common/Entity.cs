namespace Qaryati.Domain.Common;

public abstract class Entity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid Version { get; set; } = Guid.NewGuid();
}
