namespace OpenCities.Simulation.Navigation;

public struct NavNode
{
    public float X;
    public float Y;
    public float Z;
    public int FirstEdgeIndex;
    public int EdgeCount;
}

public struct NavEdge
{
    public int TargetNodeIndex;
    public float Cost;
}