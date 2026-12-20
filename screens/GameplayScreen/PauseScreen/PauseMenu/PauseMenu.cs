using GalaxyGauntlet.scripts;

public partial class PauseMenu : Node2D
{
	#region Child Nodes

	[Export]
	
	private Label PausedLabel;

    [Export]
    private UIButton ResumeButton;

    [Export]
    private UIButton RestartButton;

    [Export]
    private UIButton SettingsButton;

    [Export]
    private UIButton ExitButton;

    [Export]
    private DialogWindow2 DialogWindow2;

    [Export]
    private RichTextLabel HelpText;

	#endregion


	#region Delegates and Events

	public delegate void OnMenuChangeHandler(int menuIndex);

	public event OnMenuChangeHandler OnMenuChange = menuIndex => { };

	public delegate void OnExitHandler();

	public event OnExitHandler OnExit = () => { };

	public delegate void OnRestartHandler();

	public event OnRestartHandler OnRestart = () => { };

	#endregion


	#region Godot Overrides

	public override void _Ready()
	{
		try
		{
			GGLogger.DebugLogToFile($"Readying {nameof(PauseMenu)} prefab...");
			
			ResumeButton.Pressed += OnResumeButton;
			ResumeButton.Hovered += () => OnSetHelpText("Return to the game");
			ResumeButton.MouseExited += OnRemoveHelpText;

			RestartButton.Pressed += OnRestartButton;
			RestartButton.Hovered += () => OnSetHelpText("Restart the current level");
			RestartButton.MouseExited += OnRemoveHelpText;

			SettingsButton.Pressed += OnSettingsButton;
			SettingsButton.Hovered += () => OnSetHelpText("Open the game's settings menu");
			SettingsButton.MouseExited += OnRemoveHelpText;

			ExitButton.Pressed += OnExitButton;
			ExitButton.Hovered += () => OnSetHelpText("Exit the current level");
			ExitButton.MouseExited += OnRemoveHelpText;

			SetText();

			GGLogger.DebugLogToFile($"Successfully readied {nameof(PauseMenu)} prefab.");
		}
		catch (Exception e)
		{
			GGLogger.LogException($"Error readying {nameof(PauseMenu)}", e);
		}
	}

	#endregion


	public void SetText()
	{
		PausedLabel.Text = GameData.Archipelago.InaccessibleAlphabetRandoString("PAUSED");
		ResumeButton.ButtonText = GameData.Archipelago.InaccessibleAlphabetRandoString("Resume");
		RestartButton.ButtonText = GameData.Archipelago.InaccessibleAlphabetRandoString("Restart");
		SettingsButton.ButtonText = GameData.Archipelago.InaccessibleAlphabetRandoString("Settings");
		ExitButton.ButtonText = GameData.Archipelago.InaccessibleAlphabetRandoString("Exit");
	}


	#region Event Handlers

	private void OnSettingsButton()
	{
		OnMenuChange.Invoke(GGConstants.MenuIndexes.SettingsMenu);
	}


	private void OnResumeButton()
	{
		GameData.Level.TogglePause();
	}


	private void OnRestartButton()
	{
		OnRestart.Invoke();
	}


	private void OnExitButton()
	{
		DialogWindow2.ClearAllButtonEvents();
		DialogWindow2.ShowDialog("Are you sure you want to leave this level?", DialogButtonType.YesNo);
		DialogWindow2.YesButtonPressed += OnExit.Invoke;
		DialogWindow2.NoButtonPressed += DialogWindow2.HideDialog;
	}


	private void OnSetHelpText(string content)
	{
		HelpText.Text = GameData.Archipelago.InaccessibleAlphabetRandoString(content);
	}


	private void OnRemoveHelpText()
	{
		OnSetHelpText(string.Empty);
	}

	#endregion
}
