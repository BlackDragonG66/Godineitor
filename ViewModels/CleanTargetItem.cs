using System.Collections.Generic;
using Godineitor.Models;

namespace Godineitor.ViewModels;

public sealed class CleanTargetItem : BaseViewModel
{
    private bool _isSelected;

    public CleanTargetItem(CleanTargetDefinition definition)
    {
        Definition = definition;
    }

    public CleanTargetDefinition Definition { get; }

    public string TitleKey => Definition.TitleKey;

    public string DescriptionKey => Definition.DescriptionKey;

    public bool RequiresAdmin => Definition.RequiresAdmin;

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
                OnPropertyChanged();
            }
        }
    }

    public IEnumerable<string> ResolvePaths() => Definition.PathResolver();
}
