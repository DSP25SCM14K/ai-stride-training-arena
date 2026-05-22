using System.Text.Json.Serialization;

namespace StrideTrainingArena.Game;

public sealed record TelemetryRecord(
    [property: JsonPropertyName("tick")] int Tick,
    [property: JsonPropertyName("agent_id")] int AgentId,
    [property: JsonPropertyName("x")] float X,
    [property: JsonPropertyName("y")] float Y,
    [property: JsonPropertyName("z")] float Z,
    [property: JsonPropertyName("vx")] float Vx,
    [property: JsonPropertyName("vz")] float Vz,
    [property: JsonPropertyName("goal_x")] float GoalX,
    [property: JsonPropertyName("goal_z")] float GoalZ,
    [property: JsonPropertyName("distance_to_goal")] float DistanceToGoal,
    [property: JsonPropertyName("collision")] bool Collision,
    [property: JsonPropertyName("reward")] float Reward,
    [property: JsonPropertyName("reward_total")] float RewardTotal
);
