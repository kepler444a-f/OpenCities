namespace OpenCities.Core;

public class World
{
    private readonly List<int> _freeIds = new();
    private readonly List<int> _versions = new();
    private readonly Dictionary<Type, IComponentPool> _pools = new();
    private int _nextId = 0;

    public Entity CreateEntity()
    {
        int id;
        int version;

        if (_freeIds.Count > 0)
        {
            int lastIndex = _freeIds.Count - 1;
            id = _freeIds[lastIndex];
            _freeIds.RemoveAt(lastIndex);
            _versions[id]++;
            version = _versions[id];
        }
        else
        {
            id = _nextId++;
            _versions.Add(1);
            version = 1;
        }

        return new Entity(id, version);
    }

    public void DestroyEntity(Entity entity)
    {
        if (entity.Id >= _versions.Count || _versions[entity.Id] != entity.Version) return;

        // Strip all components from this entity
        foreach (var pool in _pools.Values)
        {
            pool.Remove(entity.Id);
        }

        // Invalidate version and queue ID for recycling
        _versions[entity.Id]++; 
        _freeIds.Add(entity.Id);
    }

    public ComponentPool<T> GetPool<T>() where T : struct
    {
        var type = typeof(T);
        if (!_pools.TryGetValue(type, out var pool))
        {
            pool = new ComponentPool<T>();
            _pools[type] = pool;
        }
        return (ComponentPool<T>)pool;
    }
}