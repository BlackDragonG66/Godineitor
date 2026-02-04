using Godineitor.Models;

namespace Godineitor.ViewModels;

public class ToolDetailViewModel : BaseViewModel
{
    private string _titleKey;
    private string _descriptionKey;
    private bool _requiresAdmin;

    public ToolDetailViewModel(ToolItem tool)
    {
        _titleKey = tool.TitleKey;
        _descriptionKey = tool.DescriptionKey;
        _requiresAdmin = tool.RequiresAdmin;
    }

    public string TitleKey
    {
        get => _titleKey;
        protected set
        {
            if (_titleKey != value)
            {
                _titleKey = value;
                OnPropertyChanged();
            }
        }
    }

    public string DescriptionKey
    {
        get => _descriptionKey;
        protected set
        {
            if (_descriptionKey != value)
            {
                _descriptionKey = value;
                OnPropertyChanged();
            }
        }
    }

    public bool RequiresAdmin
    {
        get => _requiresAdmin;
        protected set
        {
            if (_requiresAdmin != value)
            {
                _requiresAdmin = value;
                OnPropertyChanged();
            }
        }
    }

    public void UpdateTool(ToolItem tool)
    {
        TitleKey = tool.TitleKey;
        DescriptionKey = tool.DescriptionKey;
        RequiresAdmin = tool.RequiresAdmin;
    }
}
