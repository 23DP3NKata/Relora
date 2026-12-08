namespace Relora.Items.Application.Models;

public sealed class LotMediaDto
{
    public Guid Id { get; set; }

    public string Key { get; set; } = null!;
    public string Type { get; set; } = null!;

    public string Url { get; set; } = null!;

    public int SortOrder { get; set; }

    public bool IsCover { get; set; }
}
