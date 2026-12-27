using Godot;
using Shamanlands.Assets;

namespace Shamanlands.Client.UserInterface;

/// <summary>Asks the player for the directory of the original game.</summary>
internal sealed class InstallationDialog
{
    private const int FontSize = 24;
    private const string Title = "Populous: The Beginning";
    private const string SelectDirectoryAction = "select_directory";
    private const string SelectDirectoryText = "Ordner auswählen";

    private static readonly Vector2I FileDialogSize = new Vector2I(900, 600);

    private readonly ConfirmationDialog _dialog;
    private readonly Button _selectOtherButton;
    private readonly FileDialog _fileDialog;

    private GameInstallation? _suggestion;

    /// <summary>Adds the hidden dialog to the window.</summary>
    public InstallationDialog(Window window)
    {
        _dialog = new ConfirmationDialog
        {
            Title = Title,
            CancelButtonText = "Ohne Original fortfahren",
            Theme = new Theme { DefaultFontSize = FontSize },
        };
        _selectOtherButton = _dialog.AddButton("Anderen Ordner auswählen", right: false, SelectDirectoryAction);
        _dialog.Confirmed += OnConfirmed;
        _dialog.CustomAction += OnCustomAction;
        window.AddChild(_dialog);

        _fileDialog = new FileDialog
        {
            Title = "Ordner von Populous: The Beginning auswählen",
            FileMode = FileDialog.FileModeEnum.OpenDir,
            Access = FileDialog.AccessEnum.Filesystem,
            UseNativeDialog = true,
        };
        _fileDialog.DirSelected += OnDirectorySelected;
        window.AddChild(_fileDialog);
    }

    /// <summary>Occurs when the player has selected an installation.</summary>
    public event Action<GameInstallation>? InstallationSelected;

    /// <summary>Gets whether the dialog is open. The game must ignore all input in the meantime.</summary>
    public bool IsOpen
    {
        get
        {
            return _dialog.Visible || _fileDialog.Visible;
        }
    }

    /// <summary>Asks whether a found installation should be used, or for a directory if nothing was found.</summary>
    public void Show(GameInstallation? suggestion)
    {
        if (suggestion is null)
        {
            ShowQuestion("Wo ist Populous: The Beginning installiert?", suggestion: null);
            return;
        }

        ShowQuestion($"Populous: The Beginning wurde gefunden:\n\n{suggestion.RootDirectory}", suggestion);
    }

    /// <summary>Opens the directory selection.</summary>
    public void SelectDirectory()
    {
        _fileDialog.PopupCentered(FileDialogSize);
    }

    private void ShowQuestion(string text, GameInstallation? suggestion)
    {
        _suggestion = suggestion;
        _selectOtherButton.Visible = suggestion is not null;
        _dialog.DialogText = text;
        if (suggestion is null)
        {
            _dialog.OkButtonText = SelectDirectoryText;
        }
        else
        {
            _dialog.OkButtonText = "Diesen Ordner verwenden";
        }

        _dialog.PopupCentered();
    }

    private void OnConfirmed()
    {
        if (_suggestion is null)
        {
            SelectDirectory();
            return;
        }

        SelectInstallation(_suggestion);
    }

    private void OnCustomAction(StringName action)
    {
        _dialog.Hide();
        SelectDirectory();
    }

    private void OnDirectorySelected(string directory)
    {
        GameInstallation? installation = GameInstallationLocator.Open(directory);
        if (installation is null)
        {
            ShowQuestion($"In diesem Ordner ist Populous: The Beginning nicht:\n\n{directory}", suggestion: null);
            return;
        }

        SelectInstallation(installation);
    }

    private void SelectInstallation(GameInstallation installation)
    {
        if (InstallationSelected is not null)
        {
            InstallationSelected(installation);
        }
    }
}
