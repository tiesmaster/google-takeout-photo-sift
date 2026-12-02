using Tiesmaster.GoogleTakeoutPhotoSift.Core.Index;

namespace Tiesmaster.GoogleTakeoutPhotoSift.Core.Tests.Index;

public class CamerasTests
{
    [Theory]
    [InlineData("NIKON CORPORATION", "NIKON D3200", "Nikon D3200")]
    [InlineData("SONY", "DSC-TF1", "Sony DSC-TF1")]
    [InlineData("samsung", "SM-A515F", "Samsung SM-A515F")]
    [InlineData("SAMSUNG", "SAMSUNG PL55", "Samsung PL55")]
    [InlineData("Canon", "Canon EOS 5D Mark III", "Canon EOS 5D Mark III")]
    [InlineData("Apple", "iPhone 15", "Apple iPhone 15")]
    [InlineData("LGE", "Nexus 5X", "LGE Nexus 5X")]
    [InlineData(null, "Galaxy A34 5G", "Galaxy A34 5G")]
    [InlineData("HUAWEI", null, "Huawei")]
    [InlineData(" ", "\0", null)]
    [InlineData(null, null, null)]
    public void Name(string? make, string? model, string? expected) =>
        Assert.Equal(expected, Cameras.Name(make, model));
}
