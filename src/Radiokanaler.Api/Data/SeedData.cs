using Radiokanaler.Api.Models;

namespace Radiokanaler.Api.Data;

public static class SeedData
{
    public static IReadOnlyCollection<RadioModel> GetRadioModels()
    {
        return
        [
            new RadioModel
            {
                Name = "RX-100",
                MinFrequencyMHz = 136m,
                MaxFrequencyMHz = 174m,
                MaxChannels = 16,
                MaxNameLength = 8,
                Channels =
                [
                    new Channel { ChannelNumber = 1, Name = "Bas", FrequencyMHz = 150.0000m },
                    new Channel { ChannelNumber = 2, Name = "Fält", FrequencyMHz = 151.2500m },
                    new Channel { ChannelNumber = 3, Name = "Reserv", FrequencyMHz = 152.5000m }
                ]
            },
            new RadioModel
            {
                Name = "RU-50",
                MinFrequencyMHz = 400m,
                MaxFrequencyMHz = 470m,
                MaxChannels = 32,
                MaxNameLength = 10
            },
            new RadioModel
            {
                Name = "RX-200",
                MinFrequencyMHz = 136m,
                MaxFrequencyMHz = 174m,
                MaxChannels = 64,
                MaxNameLength = 12
            }
        ];
    }

    public static void SeedDatabase(AppDbContext dbContext)
    {
        if (dbContext.RadioModels.Any())
        {
            return;
        }

        dbContext.RadioModels.AddRange(GetRadioModels());
        dbContext.SaveChanges();
    }
}
