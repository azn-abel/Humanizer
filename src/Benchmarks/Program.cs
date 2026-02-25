using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Json;
using BenchmarkDotNet.Jobs;

/// <summary>
/// The entry point for the benchmarking application.
/// </summary>
public class Program
{
    /// <summary>
    /// Configures and runs the benchmarks.
    /// </summary>
    /// <param name="args">The command-line arguments passed to the application.</param>
    public static void Main(string[] args)
    {
        var config = ManualConfig.Create(DefaultConfig.Instance)
                    .AddJob(Job.Default
                        .WithRuntime(CoreRuntime.Core10_0))
                    .AddJob(Job.Default
                        .AsBaseline()
                        .WithRuntime(CoreRuntime.Core80))
                    .AddExporter(JsonExporter.Full)
                    .AddExporter(MarkdownExporter.GitHub)
                    .AddDiagnoser(MemoryDiagnoser.Default);

        BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, config);
    }
}