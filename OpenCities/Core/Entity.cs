namespace OpenCities.Core;

public readonly struct Entity : IEquatable<Entity>
{
    public readonly int Id;
    public readonly int Version; // Prevents "buggy" references to recycled entities

    public Entity(int id, int version)
    {
        Id = id;
        Version = version;
    }

    public bool Equals(Entity other) => Id == other.Id && Version == other.Version;
    public override bool Equals(object? obj) => obj is Entity other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Id, Version);
    public static bool operator ==(Entity left, Entity right) => left.Equals(right);
    public static bool operator !=(Entity left, Entity right) => !left.Equals(right);
}