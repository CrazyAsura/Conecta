namespace Conecta.Server.Domain;

public abstract class Entity
{
    protected Guid Id { get; set; }
    protected DateTime CreatedAt { get; private set; }
    protected DateTime UpdatedAt { get; private set; }

    protected Entity()
    {
        Id = Guid.CreateVersion7();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RegisterUpdate()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}