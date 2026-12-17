using MindMapMaker.Core.Models;

namespace MindMapMaker.Core.Services;

/// <summary>
/// Holds the maps opened in this app run (in memory only, Section 9 FR-19). Singleton in the app.
/// </summary>
public sealed class MindMapSessionService
{
    private readonly List<MindMapDocument> _maps = [];

    public IReadOnlyList<MindMapDocument> Maps => _maps;

    public MindMapDocument? Active { get; private set; }

    public event EventHandler? Changed;

    public MindMapDocument CreateMap(string name, string centralTitle)
    {
        var document = new MindMapDocument(name, centralTitle);
        Add(document);
        return document;
    }

    public MindMapDocument OpenSample(string key)
    {
        var document = SampleMapCatalog.Create(key);
        Add(document);
        return document;
    }

    public void Activate(MindMapDocument document)
    {
        if (!_maps.Contains(document))
        {
            throw new ArgumentException("The map is not in this session.", nameof(document));
        }

        Active = document;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Removes a map and its history. When no map is left, a sample opens so the session is never empty.</summary>
    public void Delete(MindMapDocument document)
    {
        _maps.Remove(document);
        if (_maps.Count == 0)
        {
            Add(SampleMapCatalog.Create(SampleMapCatalog.Catalog[0].Key));
        }
        else if (Active == document)
        {
            Active = _maps[^1];
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void Add(MindMapDocument document)
    {
        _maps.Add(document);
        Active = document;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
