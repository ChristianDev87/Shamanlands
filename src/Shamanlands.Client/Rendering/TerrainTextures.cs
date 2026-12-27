using Godot;
using Shamanlands.Core.Terrain;

namespace Shamanlands.Client.Rendering;

/// <summary>Textures with the terrain data of a map for the shaders. They follow the changes of the terrain.</summary>
internal sealed class TerrainTextures
{
    private const int ShadingChannels = 2;

    private readonly Heightmap _heightmap;
    private readonly TerrainShading _shading;
    private readonly int _size;
    private readonly float[] _heights;
    private readonly byte[] _landCells;
    private readonly byte[] _shadingPixels;

    /// <summary>Creates the textures.</summary>
    public TerrainTextures(Heightmap heightmap, TerrainShading shading)
    {
        _heightmap = heightmap;
        _shading = shading;
        _size = heightmap.Grid.Size;
        _heights = new float[heightmap.Grid.CellCount];
        _landCells = new byte[_heights.Length];
        _shadingPixels = new byte[_heights.Length * ShadingChannels];
        for (int i = 0; i < _heights.Length; i++)
        {
            UpdatePixel(new Cell(i % _size, i / _size));
        }

        HeightMap = TextureFactory.Create(GetHeightPixels(), _size, _size, Image.Format.Rf);
        LandCells = TextureFactory.Create(_landCells, _size, _size, Image.Format.R8);
        ShadingMap = TextureFactory.Create(_shadingPixels, _size, _size, Image.Format.Rg8);
    }

    /// <summary>Gets the terrain heights in cells.</summary>
    public ImageTexture HeightMap { get; }

    /// <summary>Gets which cells have at least one corner above the sea.</summary>
    public ImageTexture LandCells { get; }

    /// <summary>Gets shade and slope of each corner.</summary>
    public ImageTexture ShadingMap { get; }

    /// <summary>Updates the textures around changed corners.</summary>
    public void Update(IReadOnlyList<Cell> corners)
    {
        if (corners.Count == 0)
        {
            return;
        }

        foreach (Cell corner in corners)
        {
            // Shade and slope also depend on the adjacent corners
            for (int y = -1; y <= 1; y++)
            {
                for (int x = -1; x <= 1; x++)
                {
                    UpdatePixel(corner + new Cell(x, y));
                }
            }
        }

        UpdateTexture(HeightMap, GetHeightPixels(), Image.Format.Rf);
        UpdateTexture(LandCells, _landCells, Image.Format.R8);
        UpdateTexture(ShadingMap, _shadingPixels, Image.Format.Rg8);
    }

    private void UpdatePixel(Cell corner)
    {
        int index = _heightmap.Grid.GetIndex(corner);
        _heights[index] = (float)Math.Max(_heightmap.GetHeight(corner), 0) / Heightmap.UnitsPerCell;
        _landCells[index] = 0;
        if (_heightmap.IsLand(corner))
        {
            _landCells[index] = byte.MaxValue;
        }

        _shadingPixels[index * ShadingChannels] = (byte)_shading.GetShade(corner);
        _shadingPixels[index * ShadingChannels + 1] = (byte)_shading.GetSlope(corner);
    }

    private byte[] GetHeightPixels()
    {
        byte[] pixels = new byte[_heights.Length * sizeof(float)];
        Buffer.BlockCopy(_heights, 0, pixels, 0, pixels.Length);
        return pixels;
    }

    private void UpdateTexture(ImageTexture texture, byte[] pixels, Image.Format format)
    {
        using Image image = Image.CreateFromData(_size, _size, useMipmaps: false, format, pixels);
        texture.Update(image);
    }
}
