using System;
using System.Collections.Generic;

namespace Godineitor.Models;

public sealed class CleanTargetDefinition
{
    public CleanTargetDefinition(string id, string titleKey, string descriptionKey, bool requiresAdmin, Func<IEnumerable<string>> pathResolver)
    {
        Id = id;
        TitleKey = titleKey;
        DescriptionKey = descriptionKey;
        RequiresAdmin = requiresAdmin;
        PathResolver = pathResolver;
    }

    public string Id { get; }

    public string TitleKey { get; }

    public string DescriptionKey { get; }

    public bool RequiresAdmin { get; }

    public Func<IEnumerable<string>> PathResolver { get; }
}
