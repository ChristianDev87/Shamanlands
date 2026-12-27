namespace Shamanlands.Core;

/// <summary>What a game begins with: the ground and one start for every tribe.</summary>
public sealed record MapLayout(Terrain Terrain, IReadOnlyList<Cell> Starts);
