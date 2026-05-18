using System;
using System.Collections.Generic;
using System.Runtime.InteropServices; // <-- ADD THIS FOR MEMORY MARSHALING

namespace OpenCities.Simulation.Zoning;

public struct ProceduralLot
{
    public float CornerAX, CornerAZ;
    public float CornerBX, CornerBZ;
    public float CornerCX, CornerCZ;
    public float CornerDX, CornerDZ;
    
    public float TotalArea;
    public bool IsOccupied;
}

public class LotGenerator
{
    private readonly List<ProceduralLot> _activeLots = new();

    /// <summary>
    /// Takes 4 intersection nodes forming a road loop block and procedurally 
    /// subdivides the interior space into organic, variable building plots.
    /// </summary>
    public ReadOnlySpan<ProceduralLot> SubdivideBlock(
        float n1X, float n1Z, 
        float n2X, float n2Z, 
        float n3X, float n3Z, 
        float n4X, float n4Z, 
        int subdivisions = 3)
    {
        _activeLots.Clear();

        // Calculate the center mass of our road intersections
        float centerX = (n1X + n2X + n3X + n4X) / 4.0f;
        float centerZ = (n1Z + n2Z + n3Z + n4Z) / 4.0f;

        // Procedural subdivision loop
        for (int i = 0; i < subdivisions; i++)
        {
            float tStart = (float)i / subdivisions;
            float tEnd = (float)(i + 1) / subdivisions;

            // Sample points along Road Frontage A (Node 1 to Node 2)
            float frontAX = Lerp(n1X, n2X, tStart);
            float frontAZ = Lerp(n1Z, n2Z, tStart);
            float frontBX = Lerp(n1X, n2X, tEnd);
            float frontBZ = Lerp(n1Z, n2Z, tEnd);

            // Create a deep procedural property lot dipping inward toward the center
            var lot = new ProceduralLot
            {
                CornerAX = frontAX, CornerAZ = frontAZ,
                CornerBX = frontBX, CornerBZ = frontBZ,
                
                // Back corners pull dynamically toward the center point of the block
                CornerCX = Lerp(frontBX, centerX, 0.6f),
                CornerCZ = Lerp(frontBZ, centerZ, 0.6f),
                CornerDX = Lerp(frontAX, centerX, 0.6f),
                CornerDZ = Lerp(frontAZ, centerZ, 0.6f),
                IsOccupied = false
            };

            lot.TotalArea = CalculateQuadArea(lot);
            _activeLots.Add(lot);
        }

        // Direct, zero-allocation conversion from List to ReadOnlySpan
        return CollectionsMarshal.AsSpan(_activeLots);
    }

    private static float Lerp(float start, float end, float t) => start + (end - start) * t;

    private static float CalculateQuadArea(ProceduralLot lot)
    {
        float area = 0.5f * MathF.Abs(
            (lot.CornerAX * lot.CornerBZ + lot.CornerBX * lot.CornerCZ + lot.CornerCX * lot.CornerDZ + lot.CornerDX * lot.CornerAZ) -
            (lot.CornerAZ * lot.CornerBX + lot.CornerBZ * lot.CornerCX + lot.CornerCZ * lot.CornerDX + lot.CornerDZ * lot.CornerAX)
        );
        return area;
    }
}