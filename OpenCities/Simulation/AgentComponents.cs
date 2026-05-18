namespace OpenCities.Simulation;

public struct PositionComponent
{
    public float X;
    public float Y;
    public float Z;
}

public struct CitizenComponent
{
    public int Age;
    public float Happiness;
    public float Wealth;
}

public struct AgentMovementComponent
{
    private unsafe fixed int _pathNodes[16];
    
    public int PathLength;
    public int CurrentPathIndex;
    
    public float TargetX;
    public float TargetY;
    public float TargetZ;
    public float Speed;
    public bool IsMoving;

    public unsafe void SetPath(ReadOnlySpan<int> nodeIndices)
    {
        PathLength = Math.Min(nodeIndices.Length, 16);
        CurrentPathIndex = 0;
        fixed (int* p = _pathNodes)
        {
            for (int i = 0; i < PathLength; i++)
            {
                p[i] = nodeIndices[i];
            }
        }
    }

    public unsafe readonly int GetCurrentNodeIndex()
    {
        if (CurrentPathIndex >= PathLength) return -1;
        fixed (int* p = _pathNodes)
        {
            return p[CurrentPathIndex];
        }
    }
}