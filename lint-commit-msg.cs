#!/usr/bin/env dotnet

using System;
using System.IO;
using System.Text.RegularExpressions;

// ref: https://regex101.com/r/ZgMPsl/2
// language=regex
const string commitMessageRegexPattern =
    @"\A(?:(?<type>[^\(!:]+)(?:\((?<scope>[^\)]+)\))?(?<breaking>!)?: (?<description>.+))(?:(?!(?:\n{2}^(?:BREAKING[ -]CHANGE|[a-zA-Z0-9_\-]+)(?:: | #\b)[^\n:]+(\n*\b)?)+)\n{2}(?<body>(?:(?!\n{2}(?:^(?:BREAKING[ -]CHANGE|[a-zA-Z0-9_\-]+)(?:: | #\b)[^\n:]+(\n*\b)?)+).|\n+?)+?))?(?:\n{2}(?<footers>(?:^(?:BREAKING[ -]CHANGE|[a-zA-Z0-9_\-]+)(?:: | #\b)[^\n:]+(\n*\b)?)+))?(?:\n*)\Z";

const string unicodeSuccessEmoji = "\u2714"; // check_mark = ✔
const string unicodeFailureEmoji = "\u274c"; // cross_mark = ❌

try
{
    var commitMessage = File.ReadAllText(args[0]);

    // normalize new line feeds
    commitMessage = Regex.Replace(commitMessage, @"\r\n|\r|\n", "\n");

    if (Regex.IsMatch(commitMessage, commitMessageRegexPattern, RegexOptions.Multiline))
    {
        Log($"{unicodeSuccessEmoji} commit message format is valid!");
        return 0;
    }
}
catch (Exception exception)
{
    Log($"{unicodeFailureEmoji} Exception: {exception.Message}");
    return 2;
}

Log($"{unicodeFailureEmoji} commit message format is invalid!");
Log("e.g: 'feat(scope): subject' or 'fix: subject'");
Log("more info: https://www.conventionalcommits.org/en/v1.0.0/");
return 1;

static void Log(string message)
{
    Console.WriteLine($"[lint-commit-msg] {message}");
}