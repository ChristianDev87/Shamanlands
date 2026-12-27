using System.Buffers.Binary;
using System.Text;

namespace Shamanlands.Tests.Assets;

/// <summary>Creates sprite archives for tests.</summary>
internal static class SpriteArchive
{
    /// <summary>Creates an archive in which all sprites have the same size.</summary>
    public static byte[] Create(int width, int height, params byte[][] sprites)
    {
        List<byte> archive = new List<byte>(Encoding.ASCII.GetBytes("PSFB"));
        AddUInt32(archive, sprites.Length);
        int dataStart = 8 + sprites.Length * 8;
        foreach (byte[] sprite in sprites)
        {
            AddUInt32(archive, width | (height << 16));
            AddUInt32(archive, dataStart);
            dataStart += sprite.Length;
        }

        foreach (byte[] sprite in sprites)
        {
            archive.AddRange(sprite);
        }

        return archive.ToArray();
    }

    private static void AddUInt32(List<byte> data, int value)
    {
        byte[] bytes = new byte[sizeof(int)];
        BinaryPrimitives.WriteInt32LittleEndian(bytes, value);
        data.AddRange(bytes);
    }
}
