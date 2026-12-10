using System;
using System.Collections.Generic;
using System.Linq;

namespace abioticfactortool;

public static class BuildInfo
{
    public const string Version = "9r69-503912";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// 64u9-85cd
