namespace Radiokanaler.Api.Models;

public class Channel
{
    public int Id { get; set; }
    public int RadioModelId { get; set; }
    public RadioModel RadioModel { get; set; } = null!;
    public int ChannelNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal FrequencyMHz { get; set; }
}
