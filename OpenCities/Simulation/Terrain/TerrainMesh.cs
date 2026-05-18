using System;

namespace OpenCities.Simulation.Terrain;

public struct TerrainVertex
{
    public float X, Y, Z;     // Position vectors
    public float NX, NY, NZ;  // Surface normals for lighting calculation
    public float R, G, B;     // Vertex grass/dirt tonal colors
}

public class TerrainMesh
{
    public TerrainVertex[] Vertices { get; private set; }
    public uint[] Indices { get; private set; }
    
    public int Width { get; }
    public int Height { get; }
    public float CellSize { get; }

    public TerrainMesh(int width = 128, int height = 128, float cellSize = 2.0f)
    {
        Width = width;
        Height = height;
        CellSize = cellSize;

        Vertices = new TerrainVertex[width * height];
        
        // 6 indices per quad patch tile (2 triangles * 3 corners)
        Indices = new uint[(width - 1) * (height - 1) * 6];
        
        GenerateProceduralLandscape();
    }

    private void GenerateProceduralLandscape()
    {
        // 1. Compute positions and heights using procedural wave frequencies
        for (int z = 0; z < Height; z++)
        {
            for (int x = 0; x < Width; x++)
            {
                int index = z * Width + x;
                
                float worldX = x * CellSize;
                float worldZ = z * CellSize;
                
                // Sample layered noise wavelengths to form rolling natural terrain hills
                float elevation = CalculateNoise(worldX * 0.02f, worldZ * 0.02f) * 12.0f;
                elevation += CalculateNoise(worldX * 0.1f, worldZ * 0.1f) * 2.5f; // Small crags

                // Establish organic terrain color shifting based on altitude elevations
                float grassTone = 0.4f + CalculateNoise(worldX * 0.05f, worldZ * 0.05f) * 0.15f;
                float r = 0.25f;
                float g = grassTone;
                float b = 0.2f;

                if (elevation > 8.0f) // Cliff peaks color shift to mountain rock gray
                {
                    float mix = Math.Min((elevation - 8.0f) / 4.0f, 1.0f);
                    r = Lerp(r, 0.45f, mix);
                    g = Lerp(g, 0.45f, mix);
                    b = Lerp(b, 0.45f, mix);
                }

                Vertices[index] = new TerrainVertex
                {
                    X = worldX, Y = elevation, Z = worldZ,
                    NX = 0, NY = 1, NZ = 0, // Normals get calculated below
                    R = r, G = g, B = b
                };
            }
        }

        // 2. Stitch the index list together sequentially to weave the triangle mesh fabric
        int indexOffset = 0;
        for (int z = 0; z < Height - 1; z++)
        {
            for (int x = 0; x < Width - 1; x++)
            {
                uint topLeft = (uint)(z * Width + x);
                uint topRight = topLeft + 1;
                uint bottomLeft = (uint)((z + 1) * Width + x);
                uint bottomRight = bottomLeft + 1;

                // Triangle Patch One
                Indices[indexOffset++] = topLeft;
                Indices[indexOffset++] = bottomLeft;
                Indices[indexOffset++] = topRight;

                // Triangle Patch Two
                Indices[indexOffset++] = topRight;
                Indices[indexOffset++] = bottomLeft;
                Indices[indexOffset++] = bottomRight;
            }
        }

        CalculateNormals();
    }

    private void CalculateNormals()
    {
        // Compute cross products to give our surface real 3D depth gradients and lighting reflections
        for (int i = 0; i < Indices.Length; i += 3)
        {
            uint idx0 = Indices[i];
            uint idx1 = Indices[i + 1];
            uint idx2 = Indices[i + 2];

            ref var v0 = ref Vertices[idx0];
            ref var v1 = ref Vertices[idx1];
            ref var v2 = ref Vertices[idx2];

            float ux = v1.X - v0.X, uy = v1.Y - v0.Y, uz = v1.Z - v0.Z;
            float vx = v2.X - v0.X, vy = v2.Y - v0.Y, vz = v2.Z - v0.Z;

            float nx = uy * vz - uz * vy;
            float ny = uz * vx - ux * vz;
            float nz = ux * vy - uy * vx;

            v0.NX += nx; v0.NY += ny; v0.NZ += nz;
            v1.NX += nx; v1.NY += ny; v1.NZ += nz;
            v2.NX += nx; v2.NY += ny; v2.NZ += nz;
        }

        // Normalize vectors back down to a unit length of 1.0
        for (int i = 0; i < Vertices.Length; i++)
        {
            ref var v = ref Vertices[i];
            float len = MathF.Sqrt(v.NX * v.NX + v.NY * v.NY + v.NZ * v.NZ);
            if (len > 0.0f) { v.NX /= len; v.NY /= len; v.NZ /= len; }
        }
    }

    private static float CalculateNoise(float x, float z)
    {
        // High performance pseudo-random sinusoidal wave fractals for deterministic hills
        return MathF.Abs(MathF.Sin(x * 12.9898f + z * 78.233f) * 43758.5453f) % 1.0f * 2.0f - 1.0f;
    }

    private static float Lerp(float start, float end, float t) => start + (end - start) * t;
}