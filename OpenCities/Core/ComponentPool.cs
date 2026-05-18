namespace OpenCities.Core;

public interface IComponentPool
{
    void Remove(int entityId);
}

public class ComponentPool<T> : IComponentPool where T : struct
{
    // A flat array of our component data, indexed directly by Entity ID
    private T[] _components = new T[512];
    private bool[] _hasComponent = new bool[512];

    public void Set(int entityId, T component)
    {
        if (entityId >= _components.Length)
        {
            Array.Resize(ref _components, entityId * 2);
            Array.Resize(ref _hasComponent, entityId * 2);
        }

        _components[entityId] = component;
        _hasComponent[entityId] = true;
    }

    public ref T Get(int entityId)
    {
        if (entityId >= _components.Length || !_hasComponent[entityId])
        {
            throw new KeyNotFoundException($"Entity {entityId} does not have component {typeof(T).Name}");
        }
        return ref _components[entityId]; // Returns a reference to avoid copying data!
    }

    public void Remove(int entityId)
    {
        if (entityId < _hasComponent.Length)
        {
            _hasComponent[entityId] = false;
            _components[entityId] = default;
        }
    }

    public bool Has(int entityId) => entityId < _hasComponent.Length && _hasComponent[entityId];
    
    // Allows high-speed iteration over all raw data
    public Span<T> AsSpan() => _components.AsSpan();
}