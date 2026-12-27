namespace Shamanlands.Client.Rendering;

/// <summary>Position of an animation in a sprite atlas.</summary>
internal sealed class PersonAnimation
{
    /// <summary>Initializes the animation.</summary>
    public PersonAnimation(int firstCell, int frameCount, int ticksPerFrame)
    {
        FirstCell = firstCell;
        FrameCount = frameCount;
        TicksPerFrame = ticksPerFrame;
    }

    /// <summary>Gets the first cell. The frames of each direction follow each other.</summary>
    public int FirstCell { get; }

    /// <summary>Gets the number of frames per direction.</summary>
    public int FrameCount { get; }

    /// <summary>Gets the number of simulation ticks for which a frame is shown.</summary>
    public int TicksPerFrame { get; }
}
