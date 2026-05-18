using OpenCities.Core;
using OpenCities.Simulation.Navigation;
using OpenCities.Simulation.Zoning;
using OpenCities.Simulation.Terrain;

namespace OpenCities.Simulation;

public class SimulationEngine
{
    // Global sub-systems and procedural datasets
    public World World { get; }
    public NavigationRegistry Navigation { get; }
    public PathfindingSystem Pathfinder { get; }
    public LotGenerator LotGen { get; }
    public TerrainMesh Terrain { get; }
    
    private readonly MovementSystem _movementSystem;

    public SimulationEngine()
    {
        // 1. Initialize core data container modules
        World = new World();
        Navigation = new NavigationRegistry();
        Pathfinder = new PathfindingSystem();
        LotGen = new LotGenerator();
        
        // 2. Generate a 64x64 plot size map area using multi-octave wave frequencies
        Terrain = new TerrainMesh(64, 64, 2.5f);
        
        // 3. Instantiate systemic execution loops
        _movementSystem = new MovementSystem();
    }

    /// <summary>
    /// Advances the entire city simulation state by a given frame step time.
    /// </summary>
    public void Update(float deltaTime)
    {
        // Process agent path updates and continuous spatial navigation shifts
        _movementSystem.Update(World, deltaTime);
        
        // Future continuous logic loops (e.g., architectural growth or economy updates) 
        // will plug in right here.
    }

    /// <summary>
    /// Utility helper to spawn a citizen agent and immediately plot their route across the city.
    /// </summary>
    public Entity SpawnWalkingAgent(int startNodeIndex, int endNodeIndex, float movementSpeed = 3.5f)
    {
        Entity agent = World.CreateEntity();
        ref var startNode = ref Navigation.GetNode(startNodeIndex);

        // Position agent directly at the starting road intersection node coordinates
        World.GetPool<PositionComponent>().Set(agent.Id, new PositionComponent 
        { 
            X = startNode.X, 
            Y = startNode.Y, 
            Z = startNode.Z 
        });

        // Calculate their continuous journey itinerary path using the pathfinding system
        ReadOnlySpan<int> calculatedPath = Pathfinder.FindPath(Navigation, startNodeIndex, endNodeIndex);

        var moveComponent = new AgentMovementComponent { Speed = movementSpeed };
        
        if (calculatedPath.Length > 0)
        {
            moveComponent.SetPath(calculatedPath);
            
            // Prime the movement component by targeting the first intersection node choice
            int firstTargetNodeIndex = moveComponent.GetCurrentNodeIndex();
            ref var nextNode = ref Navigation.GetNode(firstTargetNodeIndex);
            
            moveComponent.TargetX = nextNode.X;
            moveComponent.TargetY = nextNode.Y;
            moveComponent.TargetZ = nextNode.Z;
            moveComponent.IsMoving = true;
        }

        World.GetPool<AgentMovementComponent>().Set(agent.Id, moveComponent);
        
        // Inject organic demographic profile identities
        World.GetPool<CitizenComponent>().Set(agent.Id, new CitizenComponent 
        { 
            Age = 20, 
            Happiness = 1.0f, 
            Wealth = 500f 
        });

        return agent;
    }
}