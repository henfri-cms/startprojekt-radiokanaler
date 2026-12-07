using Radiokanaler.Api.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Radiokanaler.Tests;

[TestClass]
public class SeedDataTests
{
    [TestMethod]
    public void GetRadioModelsReturnsThreeModelsWithUniqueNames()
    {
        var radioModels = SeedData.GetRadioModels();

        Assert.AreEqual(3, radioModels.Count);
        Assert.AreEqual(3, radioModels.Select(model => model.Name).Distinct().Count());

        var rx100 = radioModels.Single(model => model.Name == "RX-100");
        var channels = rx100.Channels.OrderBy(channel => channel.ChannelNumber).ToList();

        Assert.AreEqual(3, channels.Count);
        Assert.AreEqual(1, channels[0].ChannelNumber);
        Assert.AreEqual("Bas", channels[0].Name);
        Assert.AreEqual(150.0000m, channels[0].FrequencyMHz);
        Assert.AreEqual(2, channels[1].ChannelNumber);
        Assert.AreEqual("Fält", channels[1].Name);
        Assert.AreEqual(151.2500m, channels[1].FrequencyMHz);
        Assert.AreEqual(3, channels[2].ChannelNumber);
        Assert.AreEqual("Reserv", channels[2].Name);
        Assert.AreEqual(152.5000m, channels[2].FrequencyMHz);
    }
}
