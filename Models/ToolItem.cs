namespace Godineitor.Models;

public sealed class ToolItem
{
    public ToolItem(string id, string titleKey, string descriptionKey, bool requiresAdmin)
    {
        Id = id;
        TitleKey = titleKey;
        DescriptionKey = descriptionKey;
        RequiresAdmin = requiresAdmin;
    }

    public string Id { get; }

    public string TitleKey { get; }

    public string DescriptionKey { get; }

    public bool RequiresAdmin { get; }
}
