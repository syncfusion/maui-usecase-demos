using mind_map_maker.ViewModels;

namespace mind_map_maker.Controls;

/// <summary>Picks the outline row template. The root row has no Remove item in its context menu.</summary>
public sealed class OutlineTemplateSelector : DataTemplateSelector
{
    public DataTemplate RowTemplate { get; set; } = default!;

    public DataTemplate RootTemplate { get; set; } = default!;

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container) =>
        ((OutlineRow)item).IsRoot ? RootTemplate : RowTemplate;
}
