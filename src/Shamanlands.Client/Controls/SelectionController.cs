using Godot;
using Shamanlands.Client.Cameras;
using Shamanlands.Client.Rendering;
using Shamanlands.Core.People;
using Shamanlands.Core.Terrain;
using Shamanlands.Game;

namespace Shamanlands.Client.Controls;

/// <summary>Selects people with the mouse and sends them to a destination.</summary>
internal sealed class SelectionController
{
    // Smaller movements of the mouse still count as a click
    private const float MinDragDistance = 8;

    private readonly Window _window;
    private readonly CameraController _camera;
    private readonly GroundAreaRenderer _areaRenderer;
    private readonly GameCursor _cursor;

    private GameSession? _session;
    private WorldProjection? _projection;
    private PersonPicker? _picker;
    private Vector2 _mousePosition;
    private Vector2 _dragStart;
    private Vector2? _dragStartOnGround;
    private GroundArea? _area;
    private bool _isButtonPressed;

    /// <summary>Initializes the controller without a game.</summary>
    public SelectionController(
        Window window, CameraController camera, GroundAreaRenderer areaRenderer, GameCursor cursor)
    {
        _window = window;
        _camera = camera;
        _areaRenderer = areaRenderer;
        _cursor = cursor;
    }

    /// <summary>Gets whether an area is being drawn.</summary>
    public bool IsDragging
    {
        get
        {
            return _area is not null;
        }
    }

    /// <summary>Gets or sets whether the mouse acts on the map.</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>Starts to control a game.</summary>
    public void SetSession(GameSession session, WorldProjection projection)
    {
        Cancel();
        _session = session;
        _projection = projection;
        _picker = new PersonPicker(projection, session.World.People, GameSession.PlayerTribe);
    }

    /// <summary>Stops drawing an area.</summary>
    public void Cancel()
    {
        _isButtonPressed = false;
        _area = null;
        _areaRenderer.Hide();
    }

    /// <summary>Handles clicks and movements of the mouse.</summary>
    public void HandleInput(InputEvent inputEvent)
    {
        if (inputEvent is not InputEventMouse mouseEvent || _session is null)
        {
            return;
        }

        _mousePosition = mouseEvent.Position;
        if (!IsEnabled)
        {
            return;
        }

        if (_isButtonPressed)
        {
            UpdateDragging();
        }

        if (inputEvent is not InputEventMouseButton button)
        {
            return;
        }

        if (button.ButtonIndex == MouseButton.Right && button.Pressed)
        {
            Cancel();
            _session.Selection.Clear();
        }
        else if (button.ButtonIndex == MouseButton.Left && button.Pressed)
        {
            HandlePress(button);
        }
        else if (button.ButtonIndex == MouseButton.Left && _isButtonPressed)
        {
            HandleRelease(button);
        }
    }

    /// <summary>Updates the mouse cursor.</summary>
    public void Update(TimeSpan frameTime)
    {
        if (!IsEnabled && _isButtonPressed)
        {
            Cancel();
        }

        Person? hoveredPerson = FindHoveredPerson();
        if (_session is not null)
        {
            _session.Selection.HoveredPerson = hoveredPerson;
        }

        _cursor.SetShape(GetCursorShape(hoveredPerson));
        _cursor.Update(frameTime);
    }

    private void UpdateDragging()
    {
        bool isDragging = IsDragging || _mousePosition.DistanceTo(_dragStart) > MinDragDistance;
        if (!isDragging || _session is null || _projection is null || _dragStartOnGround is null)
        {
            return;
        }

        // Over the sky the area keeps its last size
        Vector2? end = _projection.FindGround(_mousePosition);
        if (end is not null)
        {
            int mapSize = _session.World.Map.Heightmap.Grid.Size;
            _area = new GroundArea(_dragStartOnGround.Value, end.Value, _camera.RightDirection, mapSize);
            _areaRenderer.Show(_area);
        }
    }

    private void HandlePress(InputEventMouseButton button)
    {
        if (_projection is not null && (!button.DoubleClick || !SelectSameType(button.CtrlPressed)))
        {
            _dragStartOnGround = _projection.FindGround(button.Position);
            _dragStart = button.Position;
            _isButtonPressed = true;
        }
    }

    private void HandleRelease(InputEventMouseButton button)
    {
        if (_area is not null && _picker is not null)
        {
            Select(_picker.FindInside(_area), button.CtrlPressed);
        }
        else
        {
            HandleClick(button);
        }

        Cancel();
    }

    private void HandleClick(InputEventMouseButton button)
    {
        if (_session is null || _projection is null || _picker is null)
        {
            return;
        }

        Person? person = _picker.FindAt(button.Position);
        if (person is not null)
        {
            Select(new Person[] { person }, button.CtrlPressed);
            return;
        }

        Vector2? destination = _projection.FindGround(button.Position);
        if (destination is not null)
        {
            Vector2 position = destination.Value * Heightmap.UnitsPerCell;
            _session.SendSelection((int)position.X, (int)position.Y);
        }
    }

    /// <summary>
    /// Selects all visible people of the type under the mouse. Returns <see langword="false"/> if there is nobody.
    /// </summary>
    private bool SelectSameType(bool keepSelection)
    {
        if (_picker is null)
        {
            return false;
        }

        Person? clickedPerson = _picker.FindAt(_mousePosition);
        if (clickedPerson is null)
        {
            return false;
        }

        List<Person> people = new List<Person>();
        foreach (Person person in _picker.FindInside(_window.GetVisibleRect()))
        {
            if (person.Type == clickedPerson.Type)
            {
                people.Add(person);
            }
        }

        Select(people, keepSelection);
        return true;
    }

    private void Select(IReadOnlyList<Person> people, bool keepSelection)
    {
        if (_session is null)
        {
            return;
        }

        if (!keepSelection)
        {
            _session.Selection.Clear();
        }

        _session.Selection.Add(people);
    }

    private Person? FindHoveredPerson()
    {
        if (_picker is null || IsDragging || !IsEnabled)
        {
            return null;
        }

        return _picker.FindAt(_mousePosition);
    }

    private CursorShape GetCursorShape(Person? hoveredPerson)
    {
        if (_session is null || _projection is null || IsDragging || !IsEnabled)
        {
            return CursorShape.Arrow;
        }

        if (hoveredPerson is not null)
        {
            return CursorShape.Select;
        }

        if (_session.Selection.People.Count > 0 && IsLand(_projection.FindGround(_mousePosition)))
        {
            return CursorShape.Walk;
        }

        return CursorShape.Arrow;
    }

    private bool IsLand(Vector2? position)
    {
        if (position is null || _session is null)
        {
            return false;
        }

        Cell cell = new Cell((int)position.Value.X, (int)position.Value.Y);
        return _session.World.Map.Heightmap.IsLand(cell);
    }
}
