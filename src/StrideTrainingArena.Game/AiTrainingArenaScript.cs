using System;
using System.IO;
using Stride.Engine;

namespace StrideTrainingArena.Game;

public sealed class AiTrainingArenaScript : SyncScript
{
    private SimulationState? simulation;
    private TelemetryWriter? telemetry;

    public int AgentCount { get; set; } = 10;
    public int Seed { get; set; } = 42;

    public override void Start()
    {
        simulation = new SimulationState(Seed, AgentCount);
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "stride_ai_observations.jsonl");
        telemetry = new TelemetryWriter(path);
        Log.Info($"Writing AI observations to {path}");
    }

    public override void Update()
    {
        if (simulation == null || telemetry == null)
        {
            return;
        }

        var dt = (float)Game.UpdateTime.Elapsed.TotalSeconds;
        foreach (var record in simulation.Step(dt))
        {
            telemetry.Write(record);
        }
    }

    public override void Cancel()
    {
        telemetry?.Dispose();
    }
}
