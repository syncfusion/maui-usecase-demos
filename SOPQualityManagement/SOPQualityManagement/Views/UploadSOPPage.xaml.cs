using System.ComponentModel;
using SOPQualityManagement.ViewModels;
using Syncfusion.Maui.DataForm;

namespace SOPQualityManagement.Views;

public partial class UploadSOPPage : BasePage
{
    private readonly UploadSOPViewModel _viewModel;

    public UploadSOPPage(UploadSOPViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;

        // Department, Owner and SOP Type are drop-downs filled from the reference data in sop-templates.json.
        MetadataForm.RegisterEditor(nameof(SOPMetadata.Department), DataFormEditorType.ComboBox);
        MetadataForm.RegisterEditor(nameof(SOPMetadata.Owner), DataFormEditorType.ComboBox);
        MetadataForm.RegisterEditor(nameof(SOPMetadata.SopType), DataFormEditorType.ComboBox);
        MetadataForm.ItemsSourceProvider = new MetadataSourceProvider(viewModel);

        viewModel.PropertyChanged += OnViewModelPropertyChanged;
        viewModel.Metadata.PropertyChanged += OnMetadataPropertyChanged;
        TemplateGallery.ChildAdded += (_, _) => ArrangeTemplates();
        ApplyLayout();
    }

    // Three cards in a row on desktop, one per row when compact.
    private void ArrangeTemplates()
    {
        var columns = _viewModel.IsCompact ? 1 : 3;
        TemplateGallery.ColumnDefinitions.Clear();
        TemplateGallery.RowDefinitions.Clear();
        for (var i = 0; i < columns; i++)
        {
            TemplateGallery.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        }
        var count = TemplateGallery.Children.Count;
        for (var i = 0; i < (count + columns - 1) / columns; i++)
        {
            TemplateGallery.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        }
        for (var i = 0; i < count; i++)
        {
            var card = (BindableObject)TemplateGallery.Children[i];
            Grid.SetColumn(card, i % columns);
            Grid.SetRow(card, i / columns);
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PageViewModel.IsCompact))
        {
            ApplyLayout();
        }
    }

    // The ViewModel fills Title (from the DOCX properties) and SOP Type (from a template): refresh those editors.
    private void OnMetadataPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is { } field && field != nameof(SOPMetadata.IsValid))
        {
            MetadataForm.UpdateEditor(field);
        }
    }

    private void OnSelectTemplateClicked(object? sender, EventArgs e) =>
        _viewModel.SelectTemplateCommand.Execute((sender as BindableObject)?.BindingContext as Models.SOPTemplateModel);

    private void OnContinueClicked(object? sender, EventArgs e)
    {
        // Validate shows the message under each missing field; the command checks the same rules again.
        MetadataForm.Validate();
        if (_viewModel.ContinueCommand.CanExecute(null))
        {
            _viewModel.ContinueCommand.Execute(null);
        }
    }

    /// <summary>Desktop: upload and templates on the left, metadata on the right. Compact: stacked.</summary>
    private void ApplyLayout()
    {
        var compact = _viewModel.IsCompact;
        Body.ColumnDefinitions.Clear();
        Body.RowDefinitions.Clear();
        Body.Padding = compact ? new Thickness(12) : new Thickness(24, 20);
        Body.RowSpacing = compact ? 12 : 16;
        Body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        Body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        Body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

        if (compact)
        {
            Body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Grid.SetColumn(MetadataPanel, 0);
            Grid.SetRow(MetadataPanel, 3);
        }
        else
        {
            Body.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Body.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(380)));
            Grid.SetColumn(MetadataPanel, 1);
            Grid.SetRow(MetadataPanel, 2);
        }
        foreach (var header in new View[] { (View)Body.Children[0], (View)Body.Children[1] })
        {
            Grid.SetColumnSpan(header, compact ? 1 : 2);
        }
        ArrangeTemplates();
    }

    private sealed class MetadataSourceProvider(UploadSOPViewModel viewModel) : IDataFormSourceProvider
    {
        public object GetSource(string sourceName) => sourceName switch
        {
            nameof(SOPMetadata.Department) => viewModel.Departments,
            nameof(SOPMetadata.Owner) => viewModel.Owners,
            nameof(SOPMetadata.SopType) => viewModel.SopTypes,
            _ => Array.Empty<string>()
        };
    }
}
