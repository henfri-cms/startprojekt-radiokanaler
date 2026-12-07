namespace Radiokanaler.Api.Models;

public class RadioModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal MinFrequencyMHz { get; set; }
    public decimal MaxFrequencyMHz { get; set; }
    public int MaxChannels { get; set; }
    public int MaxNameLength { get; set; }
    public ICollection<Channel> Channels { get; set; } = new List<Channel>();
}
