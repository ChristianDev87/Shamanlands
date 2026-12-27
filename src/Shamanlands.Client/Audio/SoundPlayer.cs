using Godot;
using Shamanlands.Assets;
using Shamanlands.Assets.Sounds;
using Shamanlands.Client.Cameras;
using Shamanlands.Core.Simulation;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Audio;

/// <summary>Plays the sounds of the original for the events of the simulation.</summary>
internal sealed class SoundPlayer
{
    private const string ArchiveName = "Sound/Soundd2.sdt";

    // More sounds at the same time are left out
    private const int MaxSoundCount = 24;

    // Sounds farther away from the camera target cannot be heard, in cells
    private const float HearingDistance = 26;
    private const float DistanceAttenuation = 26;
    private const float Volume = -5;

    private readonly Window _window;
    private readonly List<AudioStreamPlayer2D> _players = new List<AudioStreamPlayer2D>();
    private readonly Dictionary<WorldEventType, List<AudioStreamWav>> _clips =
        new Dictionary<WorldEventType, List<AudioStreamWav>>();
    private readonly System.Random _random = new System.Random();

    /// <summary>Initializes the player without sounds.</summary>
    public SoundPlayer(Window window)
    {
        _window = window;
        for (int i = 0; i < MaxSoundCount; i++)
        {
            // The volume does not depend on the position on the screen, only the balance between left and right
            AudioStreamPlayer2D player = new AudioStreamPlayer2D { Attenuation = 0, MaxDistance = float.MaxValue };
            window.AddChild(player);
            _players.Add(player);
        }
    }

    /// <summary>Loads the sounds of the original game.</summary>
    /// <exception cref="AssetException">The sound archive is missing or invalid.</exception>
    public void Load(GameInstallation installation)
    {
        _clips.Clear();
        using Stream archive = installation.OpenFile(ArchiveName);
        foreach (WorldEventType type in Enum.GetValues<WorldEventType>())
        {
            List<AudioStreamWav> clips = new List<AudioStreamWav>();
            foreach (int index in GetClipIndices(type))
            {
                SoundClip clip = SoundArchiveParser.Parse(archive, ArchiveName, index);
                clips.Add(new AudioStreamWav
                {
                    Format = AudioStreamWav.FormatEnum.Format16Bits,
                    MixRate = clip.SampleRate,
                    Stereo = clip.IsStereo,
                    Data = clip.Samples,
                });
            }

            _clips.Add(type, clips);
        }
    }

    /// <summary>Plays the sound of an event.</summary>
    public void Play(WorldEvent worldEvent, WorldProjection projection)
    {
        Vector2 position = new Vector2(worldEvent.X, worldEvent.Y) / Heightmap.UnitsPerCell;
        float distance = projection.GetDistanceToTarget(position);
        if (distance > HearingDistance || !_clips.TryGetValue(worldEvent.Type, out List<AudioStreamWav>? clips))
        {
            return;
        }

        foreach (AudioStreamPlayer2D player in _players)
        {
            if (player.Playing)
            {
                continue;
            }

            float relativeDistance = distance / HearingDistance;
            player.Stream = clips[_random.Next(clips.Count)];
            player.Position = GetScreenPosition(position, projection);
            player.VolumeDb = Volume - relativeDistance * relativeDistance * DistanceAttenuation;
            player.Play();
            return;
        }
    }

    // Numbers of the recordings in the archive
    private static int[] GetClipIndices(WorldEventType type)
    {
        switch (type)
        {
            case WorldEventType.StoneCircleStarted:
                return new int[] { 7 };
            case WorldEventType.StonesRising:
                return new int[] { 65, 66, 67 };
            case WorldEventType.WildmanConverted:
                return new int[] { 0 };
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, "The event has no sound.");
        }
    }

    private Vector2 GetScreenPosition(Vector2 position, WorldProjection projection)
    {
        ScreenPoint? point = projection.Project(position, height: 0);
        if (point is null)
        {
            return _window.GetVisibleRect().Size / 2;
        }

        return point.Position;
    }
}
