namespace Shamanlands.Assets.Sprites;

/// <summary>The files that contain the animations of all people.</summary>
public sealed class AnimationBank
{
    /// <summary>Initializes the animation bank.</summary>
    public AnimationBank(AssetFile sprites, AssetFile animations, AssetFile frames, AssetFile elements)
    {
        Sprites = sprites;
        Animations = animations;
        Frames = frames;
        Elements = elements;
    }

    /// <summary>Gets the sprite archive with the parts of the bodies (HSPR).</summary>
    public AssetFile Sprites { get; }

    /// <summary>Gets the first frame of each animation and direction (VSTART).</summary>
    public AssetFile Animations { get; }

    /// <summary>Gets the first element and the next frame of each frame (VFRA).</summary>
    public AssetFile Frames { get; }

    /// <summary>Gets the sprite, position and next element of each element (VELE).</summary>
    public AssetFile Elements { get; }
}
