using System.ComponentModel;
using SOPQualityManagement.ViewModels;

namespace SOPQualityManagement.Views;

public partial class SOPEditorPage : BasePage
{
    private readonly SOPEditorViewModel _viewModel;
    private bool _showDetails;

    public SOPEditorPage(SOPEditorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        viewModel.ReadContent = () => Editor.Value as string ?? string.Empty;
        viewModel.PropertyChanged += OnViewModelPropertyChanged;
        ApplyEditorState();
        ApplyLayout();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(SOPEditorViewModel.ContentRevision):
                Editor.Value = _viewModel.Html;
                ApplyEditorState();
                break;
            case nameof(SOPEditorViewModel.IsReadOnly):
                ApplyEditorState();
                break;
            case nameof(PageViewModel.IsCompact):
                ApplyLayout();
                break;
        }
    }

    // Published, approved and in-review SOPs are read-only: no toolbar and no typing.
    private void ApplyEditorState()
    {
        Editor.ReadOnly = _viewModel.IsReadOnly;
        Editor.ShowToolbar = !_viewModel.IsReadOnly;
    }

    /// <summary>Desktop: editor with the metadata panel beside it. Compact: full-width editor with a Document / Details switch.</summary>
    private void ApplyLayout()
    {
        var compact = _viewModel.IsCompact;
        Body.Padding = compact ? new Thickness(12, 12) : new Thickness(24, 16);
        Workspace.ColumnDefinitions.Clear();
        Workspace.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        if (!compact)
        {
            Workspace.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(300)));
        }
        TabStrip.IsVisible = compact;
        Grid.SetColumn(MetaPanel, compact ? 0 : 1);
        UpdateTabs();
        HeaderActions.HorizontalOptions = compact ? LayoutOptions.Start : LayoutOptions.End;
        Grid.SetColumn(HeaderActions, compact ? 0 : 1);
        Grid.SetRow(HeaderActions, compact ? 1 : 0);
        Grid.SetColumnSpan(HeaderActions, compact ? 2 : 1);
        HeaderGrid.RowDefinitions.Clear();
        HeaderGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        HeaderGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
    }

    private void UpdateTabs()
    {
        var compact = _viewModel.IsCompact;
        EditorCard.IsVisible = !compact || !_showDetails;
        MetaPanel.IsVisible = !compact || _showDetails;
        DocumentTab.Style = (Style)Application.Current!.Resources[_showDetails ? "SecondaryButton" : "PrimaryButton"];
        DetailsTab.Style = (Style)Application.Current!.Resources[_showDetails ? "PrimaryButton" : "SecondaryButton"];
    }

    private void OnDocumentTabClicked(object? sender, EventArgs e)
    {
        _showDetails = false;
        UpdateTabs();
    }

    private void OnDetailsTabClicked(object? sender, EventArgs e)
    {
        _showDetails = true;
        UpdateTabs();
    }
}
