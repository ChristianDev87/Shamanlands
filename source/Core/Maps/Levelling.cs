namespace Shamanlands.Core;

/// <summary>How strongly the ground is drawn towards building height.</summary>
/// <param name="Radius">In cells.</param>
/// <param name="Pull">Tenths of the difference that disappear at once.</param>
internal readonly record struct Levelling(int Radius, int Pull);
