namespace OpenCities.Simulation.Navigation;

public class NavigationRegistry
{
    private NavNode[] _nodes = new NavNode[1024];
    private NavEdge[] _edges = new NavEdge[4096];
    
    private int _nodeCount = 0;
    private int _edgeCount = 0;

    public int AddNode(float x, float y, float z)
    {
        if (_nodeCount >= _nodes.Length)
        {
            Array.Resize(ref _nodes, _nodes.Length * 2);
        }

        _nodes[_nodeCount] = new NavNode 
        { 
            X = x, Y = y, Z = z, 
            FirstEdgeIndex = -1, 
            EdgeCount = 0 
        };
        
        return _nodeCount++;
    }

    public void AddEdge(int fromNodeIndex, int toNodeIndex, float speedLimit = 1.0f)
    {
        if (_edgeCount >= _edges.Length)
        {
            Array.Resize(ref _edges, _edges.Length * 2);
        }

        ref var fromNode = ref _nodes[fromNodeIndex];
        ref var toNode = ref _nodes[toNodeIndex];

        float dx = toNode.X - fromNode.X;
        float dy = toNode.Y - fromNode.Y;
        float dz = toNode.Z - fromNode.Z;
        float distance = MathF.Sqrt(dx * dx + dy * dy + dz * dz);
        float cost = distance / speedLimit;

        _edges[_edgeCount] = new NavEdge 
        { 
            TargetNodeIndex = toNodeIndex, 
            Cost = cost 
        };

        if (fromNode.FirstEdgeIndex == -1)
        {
            fromNode.FirstEdgeIndex = _edgeCount;
        }
        fromNode.EdgeCount++;
        _edgeCount++;
    }

    public ReadOnlySpan<NavNode> GetNodes() => _nodes.AsSpan(0, _nodeCount);
    public ReadOnlySpan<NavEdge> GetEdges() => _edges.AsSpan(0, _edgeCount);
    
    public ref NavNode GetNode(int index) => ref _nodes[index];
    public ReadOnlySpan<NavEdge> GetNodeEdges(NavNode node) => 
        node.FirstEdgeIndex == -1 ? ReadOnlySpan<NavEdge>.Empty : _edges.AsSpan(node.FirstEdgeIndex, node.EdgeCount);
}