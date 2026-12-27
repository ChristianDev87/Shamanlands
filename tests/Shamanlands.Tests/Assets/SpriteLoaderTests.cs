using Shamanlands.Assets;
using Shamanlands.Assets.Sprites;

namespace Shamanlands.Tests.Assets;

public sealed class SpriteLoaderTests
{
    // Requires the original game, skipped on the build server
    [Theory]
    [InlineData(1, PersonEquipment.None, 1)]
    [InlineData(6, PersonEquipment.Warrior, 6)]
    [InlineData(21, PersonEquipment.Preacher, 6)]
    [InlineData(53, PersonEquipment.None, 5)]
    public void LoadAnimation_InstalledGame_ReturnsVisibleImages(int animation, PersonEquipment equipment, int frameCount)
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        SpriteLoader loader = new SpriteLoader(installation, themeIndex: 0);
        Assert.Equal(frameCount, loader.LoadAnimation(animation, direction: 0, equipment, tribe: 0).Count);
        for (int direction = 0; direction < PersonAnimationParser.DirectionCount; direction++)
        {
            foreach (AnimationFrame frame in loader.LoadAnimation(animation, direction, equipment, tribe: 0))
            {
                Assert.InRange(frame.Image.PixelKinds.Count(kind => kind == PixelKind.Opaque), 100, 1000);
                Assert.Contains(PixelKind.Shadow, frame.Image.PixelKinds);
            }
        }
    }

    [Fact]
    public void ConvertToRgba_InstalledGame_UsesAlphaForShadows()
    {
        GameInstallation? installation = GameInstallationLocator.Find();
        Assert.SkipWhen(installation is null, "The original game is not installed.");

        Sprite sprite = new Sprite(3, 1);
        sprite.PixelKinds[1] = PixelKind.Shadow;
        sprite.PixelKinds[2] = PixelKind.Opaque;

        byte[] pixels = new SpriteLoader(installation, themeIndex: 0).ConvertToRgba(sprite);

        Assert.Equal(new byte[] { 0, SpriteLoader.ShadowAlpha, 255 }, new byte[] { pixels[3], pixels[7], pixels[11] });
    }
}
