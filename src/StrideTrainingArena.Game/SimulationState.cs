using System;
using System.Collections.Generic;
using System.Numerics;

namespace StrideTrainingArena.Game;

public sealed class SimulationState
{
    private readonly Random random;
    private readonly List<Obstacle> obstacles = new();
    private readonly List<AgentState> agents = new();

    public int Tick { get; private set; }
    public IReadOnlyList<Obstacle> Obstacles => obstacles;
    public IReadOnlyList<AgentState> Agents => agents;

    public SimulationState(int seed = 42, int agentCount = 10)
    {
        random = new Random(seed);
        for (var index = 0; index < 12; index++)
        {
            obstacles.Add(new Obstacle(RandomPoint(), RandomRange(0.8f, 1.9f)));
        }

        for (var index = 0; index < agentCount; index++)
        {
            agents.Add(new AgentState(index, RandomPoint(), Vector3.Zero, RandomPoint()));
        }
    }

    public IEnumerable<TelemetryRecord> Step(float dt)
    {
        Tick++;
        foreach (var agent in agents)
        {
            var offset = agent.Goal - agent.Position;
            var distance = MathF.Max(offset.Length(), 0.001f);
            var desired = Vector3.Normalize(offset) * 7.5f;
            var avoidance = Vector3.Zero;
            var collision = false;

            foreach (var obstacle in obstacles)
            {
                var away = agent.Position - obstacle.Position;
                var obstacleDistance = MathF.Max(away.Length(), 0.001f);
                if (obstacleDistance < obstacle.Radius + 0.45f)
                {
                    collision = true;
                    agent.Collisions++;
                }
                if (obstacleDistance < obstacle.Radius + 3.2f)
                {
                    avoidance += Vector3.Normalize(away) * (1.0f - obstacleDistance / (obstacle.Radius + 3.2f)) * 10.0f;
                }
            }

            agent.Velocity = Vector3.Lerp(agent.Velocity, desired + avoidance, 0.08f);
            agent.Position += agent.Velocity * dt;
            agent.Position = Clamp(agent.Position);

            distance = Vector3.Distance(agent.Position, agent.Goal);
            var reward = -distance / 32.0f;
            if (collision)
            {
                reward -= 1.0f;
            }
            if (distance < 0.75f)
            {
                reward += 5.0f;
                agent.Goal = RandomPoint();
            }
            agent.RewardTotal += reward;

            yield return new TelemetryRecord(
                Tick,
                agent.AgentId,
                Round(agent.Position.X),
                Round(agent.Position.Y),
                Round(agent.Position.Z),
                Round(agent.Velocity.X),
                Round(agent.Velocity.Z),
                Round(agent.Goal.X),
                Round(agent.Goal.Z),
                Round(distance),
                collision,
                Round(reward),
                Round(agent.RewardTotal)
            );
        }
    }

    private Vector3 RandomPoint() => new(RandomRange(-12f, 12f), 0f, RandomRange(-12f, 12f));

    private float RandomRange(float min, float max) => min + (float)random.NextDouble() * (max - min);

    private static Vector3 Clamp(Vector3 value) => new(
        Math.Clamp(value.X, -14f, 14f),
        0f,
        Math.Clamp(value.Z, -14f, 14f)
    );

    private static float Round(float value) => MathF.Round(value * 10000f) / 10000f;
}

public sealed record Obstacle(Vector3 Position, float Radius);

public sealed class AgentState
{
    public AgentState(int agentId, Vector3 position, Vector3 velocity, Vector3 goal)
    {
        AgentId = agentId;
        Position = position;
        Velocity = velocity;
        Goal = goal;
    }

    public int AgentId { get; }
    public Vector3 Position { get; set; }
    public Vector3 Velocity { get; set; }
    public Vector3 Goal { get; set; }
    public float RewardTotal { get; set; }
    public int Collisions { get; set; }
}
