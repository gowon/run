#!/usr/bin/env dotnet
#:package Spectre.Console@*

using Spectre.Console;
using System.Runtime.InteropServices;
using System.Text;

// Ensure even the dev console on Windows can display UTF-8 characters.
if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
    System.Console.InputEncoding = System.Console.OutputEncoding = Encoding.UTF8;

AnsiConsole.MarkupLine($"Hello world from [green]dnx[/] [yellow]gist[/] :rocket: [bold italic]{string.Join(' ', args)}[/]");
