using System;
using System.Collections.Generic;
using System.Linq;

namespace abioticfactortool;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "9r69-503912";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// h2tf-ec66
