#!/usr/bin/env dotnet
#:package DotMake.CommandLine@3.1.0
#:package Microsoft.Extensions.Configuration@10.0.5
#:package Microsoft.Extensions.Configuration.Json@10.0.5

using System;
using System.IO;
using System.Linq;
using System.Text;
using DotMake.CommandLine;
using Microsoft.Extensions.Configuration;

Cli.Run<ConvertJsonToEnvironmentVariablesCommand>(args);

[CliCommand(Description = "A root cli command")]
public class ConvertJsonToEnvironmentVariablesCommand
{
    [CliArgument(Description = "Description for Argument1")]
    public FileInfo JsonPath { get; set; }

    public void Run()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile(JsonPath.FullName)
            .Build();

        var sb = new StringBuilder();
        foreach (var (key, value) in configuration.AsEnumerable()
                     // ignore meta properties
                     .Where(pair => !string.IsNullOrEmpty(pair.Value) && !pair.Key.StartsWith('$'))
                     .OrderBy(pair => pair.Key))
        {
            sb.Append($"{key.Replace(":", "__").Replace(".", "___")}={value}");
            sb.AppendLine();
        }

        Console.WriteLine(sb.ToString());
    }
}