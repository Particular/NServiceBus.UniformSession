#nullable enable

namespace NServiceBus.UniformSession.Tests;

using System;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

static partial class PublishWarnings
{
    public static void AssertNoWarnings(string output) =>
        Assert.That(FindWarnings(output), Is.Empty, "The publish emitted IL warnings.");

    public static string[] FindWarnings(string output) =>
        [.. Find(output, WarningCode()).Where(line => !IsKnownCoreWarning(line))];

    public static void AssertNoUniformSessionWarnings(string output) =>
        Assert.That(FindUniformSessionWarnings(output), Is.Empty, "NServiceBus.UniformSession emitted trim or Native AOT warnings.");

    public static string[] FindUniformSessionWarnings(string output) => Find(output, UniformSessionWarning());

    public static string[] FindConsumerWarnings(string output, string projectDirectory, params string[] warningCodes)
    {
        var comparison = projectDirectory.Contains('\\')
            ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var directory = NormalizePath(projectDirectory).TrimEnd('/') + "/";
        return [.. Lines(output).Where(line =>
        {
            var file = WarningFilePath().Match(line);
            var warning = WarningCode().Match(line);
            return file.Success && warning.Success && warningCodes.Contains(warning.Groups["code"].Value, StringComparer.OrdinalIgnoreCase)
                && NormalizePath(file.Groups["path"].Value).StartsWith(directory, comparison);
        }).Distinct()];
    }

    // The referenced Core alpha reports IL2057 for outbox replay; remove with the Core alpha that contains Particular/NServiceBus#8115.
    static bool IsKnownCoreWarning(string line) =>
        CoreWarning().IsMatch(line) && WarningCode().Match(line).Groups["code"].Value == "IL2057";

    static string[] Find(string output, Regex warning) => [.. Lines(output).Where(line => warning.IsMatch(line)).Distinct()];

    static string[] Lines(string output) => output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

    // On macOS the compiler can resolve the /var symlink in a temporary project path.
    static string NormalizePath(string path) =>
        path.StartsWith("/private/var/", StringComparison.Ordinal) ? path["/private".Length..] : path.Replace('\\', '/');

    [GeneratedRegex(@"warning (?<code>IL\d{4}):", RegexOptions.IgnoreCase)]
    private static partial Regex WarningCode();

    [GeneratedRegex(@"^\s*(?<path>.+?)\(\d+(,\d+)*\): ")]
    private static partial Regex WarningFilePath();

    [GeneratedRegex("""
        (?:
            (?:\bNServiceBus\.Core(?:[/\\]|\.dll\b)|fastexpressioncompiler\.internal\.src|particular\.licensing\.sources)
            .*? warning\s IL[23]\d{3}:
          | ^\s* (?:NServiceBus\.|FastExpressionCompiler\.|Particular\.Licensing\.) .*? :\s*
            (?:(?:Trim|AOT)\s analysis\s)? warning\s IL[23]\d{3}:
          | warning\s IL[23]\d{3}: \s* (?:(?:Method|Field|Type)\s+'?)?
            (?:NServiceBus\.|FastExpressionCompiler\.|Particular\.Licensing\.|Assembly\s 'NServiceBus\.Core')
        )
        """, RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex CoreWarning();

    // ILLink can report a member without a source location; the component's internal types live in the global namespace.
    [GeneratedRegex("""
        (?:
            (?:[/\\]src[/\\]UniformSession[/\\]|\bNServiceBus\.UniformSession\.dll\b)
            .*? warning\s IL[23]\d{3}:
          | ^\s* (?:NServiceBus\.UniformSession\.|(?:CurrentSessionHolder|MessageSession|PipelineContextSession|RegisterCurrentSessionBehavior|UniformSessionFeature)\b) .*? :\s*
            (?:(?:Trim|AOT)\s analysis\s)? warning\s IL[23]\d{3}:
          | warning\s IL[23]\d{3}: \s* (?:(?:Method|Field|Type)\s+'?)?
            (?:NServiceBus\.UniformSession\.|Assembly\s 'NServiceBus\.UniformSession'|(?:CurrentSessionHolder|MessageSession|PipelineContextSession|RegisterCurrentSessionBehavior|UniformSessionFeature)\b)
        )
        """, RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex UniformSessionWarning();
}
