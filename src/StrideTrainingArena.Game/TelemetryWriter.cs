using System;
using System.IO;
using System.Text.Json;

namespace StrideTrainingArena.Game;

public sealed class TelemetryWriter : IDisposable
{
    private readonly StreamWriter writer;
    private readonly JsonSerializerOptions options = new() { WriteIndented = false };

    public TelemetryWriter(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
        writer = new StreamWriter(path, append: false);
    }

    public void Write(TelemetryRecord record)
    {
        writer.WriteLine(JsonSerializer.Serialize(record, options));
    }

    public void Dispose()
    {
        writer.Flush();
        writer.Dispose();
    }
}
