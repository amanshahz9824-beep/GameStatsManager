using GameStatsManager.Exceptions;

namespace GameStatsManager.Models;

/// <summary>Base class for anything identified by a positive numeric ID.</summary>
public abstract class EntityBase
{
    protected EntityBase(int id)
    {
        if (id <= 0) throw new ValidationException("ID must be a positive whole number.");
        Id = id;
    }

    public int Id { get; }

    /// <summary>Each entity type decides how to describe itself (polymorphism).</summary>
    public abstract string Describe();

    public override string ToString() => Describe();
}
