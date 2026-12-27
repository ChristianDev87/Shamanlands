using System.Buffers.Binary;

namespace Shamanlands.Assets.Sprites;

/// <summary>Assembles the images of people from the elements of an animation bank.</summary>
public static class PersonAnimationParser
{
    /// <summary>Width and height of an image in pixels.</summary>
    public const int ImageSize = 64;

    /// <summary>Horizontal position of the feet in an image.</summary>
    public const int FootX = 32;

    /// <summary>Vertical position of the feet in an image.</summary>
    public const int FootY = 54;

    /// <summary>Number of stored directions. The other three of the eight are mirrored.</summary>
    public const int DirectionCount = 5;

    private const int DirectionsPerAnimation = 8;
    private const int AnimationEntrySize = 4;

    private const int FrameSize = 8;
    private const int WidthOffset = 2;
    private const int HeightOffset = 3;
    private const int NextFrameOffset = 6;

    // Offsets within an element
    private const int ElementSize = 10;
    private const int SpriteOffset = 0;
    private const int XOffset = 2;
    private const int YOffset = 4;
    private const int FlagsOffset = 6;
    private const int NextElementOffset = 8;

    // The sprite is stored as an offset into a table with six bytes per entry, starting with 1
    private const int SpriteEntrySize = 6;

    // Protects against endless lists in damaged files
    private const int MaxElementCount = 64;
    private const int MaxFrameCount = 256;

    private const int MirrorFlag = 1;
    private const int ShadowFlag = 4;
    private const int LayerMask = 0x1F0;
    private const int VariantShift = 9;
    private const int VariantMask = 3;

    private const int BodyLayer = 0;
    private const int TribeLayer = 0x10;
    private const int WeaponLayer = 0x20;
    private const int PreacherLayer = 0x30;

    /// <summary>Returns the frames of an animation.</summary>
    /// <param name="bank">The animation bank.</param>
    /// <param name="animation">Index of the animation.</param>
    /// <param name="direction">Direction from 0 (towards the camera) to 4 (away from the camera).</param>
    /// <param name="equipment">The equipment of the person.</param>
    /// <param name="tribe">Index of the tribe whose color is worn.</param>
    /// <exception cref="AssetException">A file is invalid.</exception>
    public static IReadOnlyList<AnimationFrame> Parse(
        AnimationBank bank, int animation, int direction, PersonEquipment equipment, int tribe)
    {
        List<AnimationFrame> frames = new List<AnimationFrame>();
        foreach (int frame in FindFrames(bank, animation, direction))
        {
            ReadOnlySpan<byte> record = GetRecord(bank.Frames, frame, FrameSize);
            Sprite image = ComposeImage(bank, frame, equipment, tribe);
            frames.Add(new AnimationFrame(image, record[WidthOffset], record[HeightOffset]));
        }

        return frames;
    }

    private static List<int> FindFrames(AnimationBank bank, int animation, int direction)
    {
        ReadOnlySpan<byte> entry = GetRecord(
            bank.Animations, animation * DirectionsPerAnimation + direction, AnimationEntrySize);
        List<int> frames = new List<int>();
        int frame = BinaryPrimitives.ReadUInt16LittleEndian(entry);

        // The last frame refers to the first one again
        while (frame != 0 && !frames.Contains(frame))
        {
            if (frames.Count == MaxFrameCount)
            {
                throw new AssetException(bank.Frames.Name, $"Animation {animation} does not end.");
            }

            frames.Add(frame);
            frame = BinaryPrimitives.ReadUInt16LittleEndian(GetRecord(bank.Frames, frame, FrameSize)[NextFrameOffset..]);
        }

        return frames;
    }

    private static Sprite ComposeImage(AnimationBank bank, int frame, PersonEquipment equipment, int tribe)
    {
        Sprite image = new Sprite(ImageSize, ImageSize);
        int elementIndex = BinaryPrimitives.ReadUInt16LittleEndian(GetRecord(bank.Frames, frame, FrameSize));
        for (int i = 0; elementIndex != 0; i++)
        {
            if (i == MaxElementCount)
            {
                throw new AssetException(bank.Elements.Name, $"Frame {frame} does not end.");
            }

            ReadOnlySpan<byte> element = GetRecord(bank.Elements, elementIndex, ElementSize);
            if (IsVisible(BinaryPrimitives.ReadUInt16LittleEndian(element[FlagsOffset..]), equipment, tribe))
            {
                DrawElement(image, bank.Sprites, element);
            }

            elementIndex = BinaryPrimitives.ReadUInt16LittleEndian(element[NextElementOffset..]);
        }

        return image;
    }

    private static bool IsVisible(int flags, PersonEquipment equipment, int tribe)
    {
        if ((flags & ShadowFlag) != 0)
        {
            return true;
        }

        int variant = (flags >> VariantShift) & VariantMask;
        switch (flags & LayerMask)
        {
            case BodyLayer:
                return true;
            case TribeLayer:
                return variant == tribe;
            case WeaponLayer:
                return (variant == 1 && equipment == PersonEquipment.Firewarrior) ||
                    (variant == 2 && equipment == PersonEquipment.Warrior) ||
                    (variant == 3 && equipment == PersonEquipment.Spy);
            case PreacherLayer:
                return variant == 1 && equipment == PersonEquipment.Preacher;
            default:
                return false;
        }
    }

    private static void DrawElement(Sprite image, AssetFile sprites, ReadOnlySpan<byte> element)
    {
        int spriteIndex = BinaryPrimitives.ReadUInt16LittleEndian(element[SpriteOffset..]) / SpriteEntrySize - 1;
        Sprite sprite = SpriteParser.Parse(sprites, spriteIndex);
        int left = FootX + BinaryPrimitives.ReadInt16LittleEndian(element[XOffset..]);
        int top = FootY + BinaryPrimitives.ReadInt16LittleEndian(element[YOffset..]);
        int flags = BinaryPrimitives.ReadUInt16LittleEndian(element[FlagsOffset..]);
        bool isMirrored = (flags & MirrorFlag) != 0;
        PixelKind kind = PixelKind.Opaque;
        if ((flags & ShadowFlag) != 0)
        {
            kind = PixelKind.Shadow;
        }

        for (int i = 0; i < sprite.Pixels.Length; i++)
        {
            int column = i % sprite.Width;
            if (isMirrored)
            {
                column = sprite.Width - 1 - column;
            }

            int x = left + column;
            int y = top + i / sprite.Width;
            bool isInside = x >= 0 && x < ImageSize && y >= 0 && y < ImageSize;
            if (isInside && sprite.PixelKinds[i] == PixelKind.Opaque)
            {
                image.Pixels[y * ImageSize + x] = sprite.Pixels[i];
                image.PixelKinds[y * ImageSize + x] = kind;
            }
        }
    }

    private static ReadOnlySpan<byte> GetRecord(AssetFile file, int index, int size)
    {
        if (index < 0 || (index + 1L) * size > file.Data.Length)
        {
            throw new AssetException(file.Name, $"Entry {index} does not exist.");
        }

        return file.Data.AsSpan(index * size, size);
    }
}
