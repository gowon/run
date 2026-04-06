#!/usr/bin/env dotnet
#:package Microsoft.Extensions.Configuration@10.0.5
#:package Microsoft.Extensions.Configuration.Json@10.0.5

using System.Text;
using Microsoft.Extensions.Configuration;

var json = new FileInfo(args[0]);
var configuration = new ConfigurationBuilder()
    .AddJsonFile(json.FullName)
    .Build();

var sb = new StringBuilder();
foreach ((var key, var value) in configuration.AsEnumerable()
    // ignore meta properties
    .Where(pair => !string.IsNullOrEmpty(pair.Value) && !pair.Key.StartsWith("$"))
    .OrderBy(pair => pair.Key))
{
    sb.AppendFormat("{0}={1}", key.Replace(":", "__").Replace(".", "___"), value);
    sb.AppendLine();
}

Console.WriteLine(sb.ToString());