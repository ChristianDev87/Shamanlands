using Godot;

namespace Shamanlands.Client.Rendering;

/// <summary>
/// Moves the clouds with the camera and the wind. All values were measured in the original.
/// </summary>
internal sealed class CloudMotion
{
    private const float TextureSize = 512;
    private const float TexelsPerCell = 4;

    // The clouds turn only half as fast as the camera
    private const float RotationFactor = 0.5f;

    // The wind has the same effect as a camera that moves to the east (x) and to the south (y), in cells per second
    private static readonly Vector2 WindMovement = new Vector2(-3.85f, 2.6f);

    /// <summary>Gets the rotation of the clouds in radians.</summary>
    public float Rotation { get; private set; }

    /// <summary>Gets the offset of the clouds in texels.</summary>
    public Vector2 Offset { get; private set; }

    /// <summary>Moves the clouds back to the start of a level.</summary>
    public void Reset()
    {
        Offset = Vector2.Zero;
    }

    /// <summary>Updates the clouds by the time of a frame.</summary>
    /// <param name="deltaTime">Time of the frame in seconds.</param>
    /// <param name="heading">Clockwise camera rotation from north in turns. It must not jump after a full turn.</param>
    /// <param name="cameraMovement">
    /// Camera movement of the frame to the right (x) and backward (y), relative to the camera, in cells.
    /// </param>
    public void Update(float deltaTime, float heading, Vector2 cameraMovement)
    {
        float cameraRotation = heading * Mathf.Tau;
        Rotation = cameraRotation * RotationFactor;

        Vector2 movement = cameraMovement + WindMovement.Rotated(-cameraRotation) * deltaTime;
        Vector2 texels = new Vector2(movement.X, -movement.Y) * TexelsPerCell;
        Offset = (Offset + texels.Rotated(-Rotation)).PosMod(TextureSize);
    }
}
