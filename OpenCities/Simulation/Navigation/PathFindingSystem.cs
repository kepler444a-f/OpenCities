using System;

namespace OpenCities.Simulation.Navigation;

public struct PathNodeState
{
    public float GCost;
    public float HCost;
    public int ParentNodeIndex;
    public bool IsOpen;
    public bool IsClosed;

    public readonly float FCost => GCost + HCost;
}

public class PathfindingSystem
{
    private PathNodeState[] _nodeStates = new PathNodeState[1024];
    private int[] _workingPath = new int[64];

    private void EnsureBufferCapacity(int nodeCount)
    {
        if (nodeCount > _nodeStates.Length)
        {
            Array.Resize(ref _nodeStates, Math.Max(nodeCount, _nodeStates.Length * 2));
        }
    }

    public ReadOnlySpan<int> FindPath(NavigationRegistry registry, int startNodeIndex, int endNodeIndex)
    {
        var nodes = registry.GetNodes();
        if (startNodeIndex < 0 || startNodeIndex >= nodes.Length || 
            endNodeIndex < 0 || endNodeIndex >= nodes.Length)
        {
            return ReadOnlySpan<int>.Empty;
        }

        if (startNodeIndex == endNodeIndex) return ReadOnlySpan<int>.Empty;

        EnsureBufferCapacity(nodes.Length);
        
        for (int i = 0; i < nodes.Length; i++)
        {
            _nodeStates[i] = new PathNodeState 
            { 
                GCost = float.MaxValue, 
                HCost = 0, 
                ParentNodeIndex = -1, 
                IsOpen = false, 
                IsClosed = false 
            };
        }

        ref var startNode = ref registry.GetNode(startNodeIndex);
        ref var endNode = ref registry.GetNode(endNodeIndex);

        _nodeStates[startNodeIndex].GCost = 0;
        _nodeStates[startNodeIndex].HCost = CalculateHeuristic(startNode, endNode);
        _nodeStates[startNodeIndex].IsOpen = true;

        while (true)
        {
            int currentNodeIndex = -1;
            float lowestFCost = float.MaxValue;

            for (int i = 0; i < nodes.Length; i++)
            {
                if (!_nodeStates[i].IsOpen || _nodeStates[i].IsClosed) continue;
                
                if (_nodeStates[i].FCost < lowestFCost)
                {
                    lowestFCost = _nodeStates[i].FCost;
                    currentNodeIndex = i;
                }
            }

            if (currentNodeIndex == -1) return ReadOnlySpan<int>.Empty;

            if (currentNodeIndex == endNodeIndex)
            {
                return RetracePath(startNodeIndex, endNodeIndex);
            }

            _nodeStates[currentNodeIndex].IsOpen = false;
            _nodeStates[currentNodeIndex].IsClosed = true;

            var currentNode = nodes[currentNodeIndex];
            var edges = registry.GetNodeEdges(currentNode);

            for (int i = 0; i < edges.Length; i++)
            {
                var edge = edges[i];
                int neighborIndex = edge.TargetNodeIndex;

                if (_nodeStates[neighborIndex].IsClosed) continue;

                float tentativeGCost = _nodeStates[currentNodeIndex].GCost + edge.Cost;

                if (tentativeGCost < _nodeStates[neighborIndex].GCost)
                {
                    ref var neighborState = ref _nodeStates[neighborIndex];
                    neighborState.ParentNodeIndex = currentNodeIndex;
                    neighborState.GCost = tentativeGCost;
                    
                    if (!neighborState.IsOpen)
                    {
                        ref var targetNode = ref registry.GetNode(neighborIndex);
                        neighborState.HCost = CalculateHeuristic(targetNode, endNode);
                        neighborState.IsOpen = true;
                    }
                }
            }
        }
    }

    private static float CalculateHeuristic(NavNode a, NavNode b)
    {
        float dx = b.X - a.X;
        float dy = b.Y - a.Y;
        float dz = b.Z - a.Z;
        return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    private ReadOnlySpan<int> RetracePath(int startNodeIndex, int endNodeIndex)
    {
        int count = 0;
        int curr = endNodeIndex;

        while (curr != startNodeIndex && curr != -1)
        {
            count++;
            curr = _nodeStates[curr].ParentNodeIndex;
        }
        count++;

        if (count > _workingPath.Length)
        {
            Array.Resize(ref _workingPath, count * 2);
        }

        curr = endNodeIndex;
        for (int i = count - 1; i >= 0; i--)
        {
            _workingPath[i] = curr;
            curr = _nodeStates[curr].ParentNodeIndex;
        }

        return _workingPath.AsSpan(0, count);
    }
}