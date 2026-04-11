#!/usr/bin/env dotnet
#:package DotMake.CommandLine@3.1.0
#:package Microsoft.Extensions.Configuration@10.0.5
#:package Microsoft.Extensions.Configuration.Json@10.0.5
#:property Product=convert-json-config.cs
#:property Version=0.1.0
#:property Nullable=enable

using System;
using System.IO;
using System.Linq;
using System.Text;
using DotMake.CommandLine;
using Microsoft.Extensions.Configuration;

Cli.Run<ConvertJsonToEnvironmentVariablesCommand>(args, new CliSettings { Theme = CliTheme.Blue });

[CliCommand(Description = "A tool to convert JSON configuration files into ASP.NET Core-style environment variables",
    NameAutoGenerate = CliNameAutoGenerate.All ^ CliNameAutoGenerate.Options,
    ShortFormAutoGenerate = CliNameAutoGenerate.None)]
public class ConvertJsonToEnvironmentVariablesCommand
{
    [CliArgument(Description = "Path of the JSON configuration file", Required = false)]
    public FileInfo? JsonPath { get; set; } = null;

    [CliOption(Description = "Path of the environment variables file", Aliases = ["-o", "--output"], Required = false)]
    public FileInfo? OutputFilePath { get; set; } = null;

    [CliOption(Description = "Preserve periods in environment variable keys instead of replacing with 3 underscores",
        Aliases = ["-p", "--preserve-periods"], Required = false)]
    public bool PreservePeriodsInKey { get; set; }

    public void Run(CliContext context)
    {
        if (!context.Result.HasArgs || JsonPath == null)
        {
            context.ShowHelp();
            return;
        }

        var configuration = new ConfigurationBuilder()
            .AddJsonFile(JsonPath.FullName)
            .Build();

        var sb = new StringBuilder();
        foreach (var (key, value) in configuration.AsEnumerable()
                     // ignore meta properties
                     .Where(pair => !string.IsNullOrEmpty(pair.Value) && !pair.Key.StartsWith('$'))
                     .OrderBy(pair => pair.Key))
        {
            var transformed = PreservePeriodsInKey
                ? key.Replace(":", "__")
                : key.Replace(":", "__").Replace(".", "___");
            sb.AppendLine($"{transformed}={value}");
        }

        if (OutputFilePath != null)
        {
            OutputFilePath.Directory?.Create();
            File.WriteAllText(OutputFilePath.FullName, sb.ToString());
            Console.WriteLine($"Environment variables saved to '{OutputFilePath.FullName}'.");
            return;
        }

        Console.WriteLine(sb.ToString());
    }
}