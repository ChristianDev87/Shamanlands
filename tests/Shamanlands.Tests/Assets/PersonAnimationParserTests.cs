using System.Buffers.Binary;
using Shamanlands.Assets;
using Shamanlands.Assets.Sprites;

namespace Shamanlands.Tests.Assets;

public sealed class PersonAnimationParserTests
{
    private const int FootPixel = PersonAnimationParser.FootY * PersonAnimationParser.ImageSize + PersonAnimationParser.FootX;

    private readonly byte[] _animations = new byte[8 * 4];
    private readonly byte[] _frames = new byte[3 * 8];
    private readonly byte[] _elements = new byte[4 * 10];

    public PersonAnimationParserTests()
    {
        // The animation consists of frames 1 and 2, then it starts again
        Write(_animations, 0, 1);
        Write(_frames, 1 * 8, 1);
        Write(_frames, 1 * 8 + 6, 2);
        Write(_frames, 2 * 8, 1);
        Write(_frames, 2 * 8 + 6, 1);
    }

    [Fact]
    public void Parse_TwoFrames_ReturnsBoth()
    {
        AddElement(1, sprite: 0, x: 0, flags: 0, next: 0);

        Assert.Equal(2, Parse(PersonEquipment.None, tribe: 0).Count);
    }

    [Fact]
    public void Parse_Frame_ReturnsStoredSize()
    {
        AddElement(1, sprite: 0, x: 0, flags: 0, next: 0);
        _frames[1 * 8 + 2] = 21;
        _frames[1 * 8 + 3] = 26;

        AnimationFrame frame = Parse(PersonEquipment.None, tribe: 0)[0];

        Assert.Equal(21, frame.Width);
        Assert.Equal(26, frame.Height);
    }

    [Fact]
    public void Parse_Body_DrawsAtFoot()
    {
        AddElement(1, sprite: 0, x: 0, flags: 0, next: 0);

        Sprite image = Parse(PersonEquipment.None, tribe: 0)[0].Image;

        Assert.Equal(5, image.Pixels[FootPixel]);
        Assert.Equal(6, image.Pixels[FootPixel + 1]);
    }

    [Fact]
    public void Parse_MirrorFlag_MirrorsSprite()
    {
        AddElement(1, sprite: 0, x: 0, flags: 1, next: 0);

        Assert.Equal(6, Parse(PersonEquipment.None, tribe: 0)[0].Image.Pixels[FootPixel]);
    }

    [Fact]
    public void Parse_ShadowFlag_ReturnsShadowBelowBody()
    {
        AddElement(1, sprite: 0, x: -1, flags: 4, next: 2);
        AddElement(2, sprite: 0, x: 0, flags: 0, next: 0);

        Sprite image = Parse(PersonEquipment.None, tribe: 0)[0].Image;

        Assert.Equal(PixelKind.Shadow, image.PixelKinds[FootPixel - 1]);
        Assert.Equal(PixelKind.Opaque, image.PixelKinds[FootPixel]);
    }

    [Theory]
    [InlineData(0x210, PersonEquipment.None, 1, true)]
    [InlineData(0x210, PersonEquipment.None, 2, false)]
    [InlineData(0x420, PersonEquipment.Warrior, 0, true)]
    [InlineData(0x420, PersonEquipment.Firewarrior, 0, false)]
    [InlineData(0x230, PersonEquipment.Preacher, 0, true)]
    [InlineData(0x230, PersonEquipment.None, 0, false)]
    public void Parse_Layer_DependsOnTribeAndEquipment(int flags, PersonEquipment equipment, int tribe, bool isVisible)
    {
        AddElement(1, sprite: 0, x: 0, flags, next: 0);

        Assert.Equal(isVisible, Parse(equipment, tribe)[0].Image.PixelKinds[FootPixel] == PixelKind.Opaque);
    }

    [Fact]
    public void Parse_EndlessElements_ThrowsAssetException()
    {
        AddElement(1, sprite: 0, x: 0, flags: 0, next: 1);

        Assert.Throws<AssetException>(() => Parse(PersonEquipment.None, tribe: 0));
    }

    private IReadOnlyList<AnimationFrame> Parse(PersonEquipment equipment, int tribe)
    {
        byte[] sprites = SpriteArchive.Create(2, 1, new byte[] { 2, 5, 6, 0 });
        AnimationBank bank = new AnimationBank(
            new AssetFile("sprites", sprites),
            new AssetFile("animations", _animations),
            new AssetFile("frames", _frames),
            new AssetFile("elements", _elements));
        return PersonAnimationParser.Parse(bank, animation: 0, direction: 0, equipment, tribe);
    }

    private void AddElement(int index, int sprite, int x, int flags, int next)
    {
        Write(_elements, index * 10, (sprite + 1) * 6);
        Write(_elements, index * 10 + 2, x);
        Write(_elements, index * 10 + 6, flags);
        Write(_elements, index * 10 + 8, next);
    }

    private static void Write(byte[] data, int offset, int value)
    {
        BinaryPrimitives.WriteInt16LittleEndian(data.AsSpan(offset), (short)value);
    }
}
