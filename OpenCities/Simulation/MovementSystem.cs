using OpenCities.Core;
// Make sure this using statement is here to link your components!
using OpenCities.Simulation; 

namespace OpenCities.Simulation;

public class MovementSystem
{
    public void Update(World world, float deltaTime)
    {
        var positionPool = world.GetPool<PositionComponent>();
        var movementPool = world.GetPool<AgentMovementComponent>();

        var positions = positionPool.AsSpan();
        var movements = movementPool.AsSpan();

        for (int i = 0; i < movements.Length; i++)
        {
            if (!movementPool.Has(i) || !positionPool.Has(i)) continue;

            ref var move = ref movements[i];
            if (!move.IsMoving) continue;

            ref var pos = ref positions[i];

            float dx = move.TargetX - pos.X;
            float dy = move.TargetY - pos.Y;
            float dz = move.TargetZ - pos.Z;
            float distance = MathF.Sqrt(dx * dx + dy * dy + dz * dz);

            if (distance < 0.1f)
            {
                pos.X = move.TargetX;
                pos.Y = move.TargetY;
                pos.Z = move.TargetZ;
                move.IsMoving = false;
            }
            else
            {
                float step = move.Speed * deltaTime;
                if (step > distance) step = distance;

                pos.X += (dx / distance) * step;
                pos.Y += (dy / distance) * step;
                pos.Z += (dz / distance) * step;
            }
        }
    }
}