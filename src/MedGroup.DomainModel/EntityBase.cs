namespace MedGroup.DomainModel;

public abstract class EntityBase
{
    public Guid Id { get; private set; } = Guid.NewGuid();
}
