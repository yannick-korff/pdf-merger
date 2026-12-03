namespace PdfMerger.Core;

/// <summary>
/// The files to merge in the order of the merged file.
/// The user interface only shows this list and calls its methods, so the whole behavior is tested here.
/// </summary>
public sealed class MergeList
{
    private readonly List<MergeEntry> entries = new();
    private int nextId = 1;

    public IReadOnlyList<MergeEntry> Entries => entries;

    public int Count => entries.Count;

    public int SelectedPageCount => entries.Sum(entry => entry.SelectedPageCount);

    public int TotalPageCount => entries.Sum(entry => entry.PageCount);

    public bool CanMerge => SelectedPageCount > 0;

    public MergeEntry Add(SourcePdf pdf)
    {
        var entry = new MergeEntry(nextId, pdf);
        nextId++;
        entries.Add(entry);
        return entry;
    }

    public void Remove(MergeEntry entry)
    {
        entries.Remove(entry);
    }

    public void Clear()
    {
        entries.Clear();
    }

    public int IndexOf(MergeEntry entry)
    {
        return entries.IndexOf(entry);
    }

    public bool IsFirst(MergeEntry entry)
    {
        return IndexOf(entry) == 0;
    }

    public bool IsLast(MergeEntry entry)
    {
        return IndexOf(entry) == entries.Count - 1;
    }

    public void MoveUp(MergeEntry entry)
    {
        int index = IndexOf(entry);

        if (index > 0)
        {
            Move(index, index - 1);
        }
    }

    public void MoveDown(MergeEntry entry)
    {
        int index = IndexOf(entry);

        if (index >= 0 && index < entries.Count - 1)
        {
            Move(index, index + 1);
        }
    }

    /// <summary>
    /// The moved entry takes the place of the entry at <paramref name="toIndex"/>: behind it when moved down,
    /// in front of it when moved up.
    /// </summary>
    public void Move(int fromIndex, int toIndex)
    {
        CheckIndex(fromIndex, nameof(fromIndex));
        CheckIndex(toIndex, nameof(toIndex));

        MergeEntry entry = entries[fromIndex];
        entries.RemoveAt(fromIndex);
        entries.Insert(toIndex, entry);
    }

    private void CheckIndex(int index, string parameterName)
    {
        if (index < 0 || index >= entries.Count)
        {
            throw new ArgumentOutOfRangeException(
                parameterName, index, $"The list has the positions 0 to {entries.Count - 1}.");
        }
    }
}
