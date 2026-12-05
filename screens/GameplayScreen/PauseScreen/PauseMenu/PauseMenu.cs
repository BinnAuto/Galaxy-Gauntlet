using GalaxyGauntlet.scripts;

public partial class PauseMenu : Node2D
{
	#region Child Nodes

	private UIButton SettingsButton;

	private UIButton ResumeButton;

	private UIButton ExitButton;

	private DialogWindow2 DialogWindow2;

    private RichTextLabel HelpText;

    #endregion


    #region Delegates and Events

    public delegate void OnMenuChangeHandler(int menuIndex);

	public event OnMenuChangeHandler OnMenuChange = menuIndex => { };

	public delegate void OnExitHandler();

	public event OnExitHandler OnExit = () => { };

	#endregion


	#region Godot Overrides

	public override void _Ready()
	{
		SettingsButton = (UIButton)GetNode(nameof(SettingsButton));
		SettingsButton.Pressed += OnSettingsButton;
		SettingsButton.Hovered += () => OnSetHelpText("Open the game's settings menu.");
		SettingsButton.MouseExited += OnRemoveHelpText;

		ResumeButton = (UIButton)GetNode(nameof(ResumeButton));
		ResumeButton.Pressed += OnResumeButton;
        ResumeButton.Hovered += () => OnSetHelpText("Return to the game.");
        ResumeButton.MouseExited += OnRemoveHelpText;

        ExitButton = (UIButton)GetNode(nameof(ExitButton));
		ExitButton.Pressed += OnExitButton;
        ExitButton.Hovered += OnRemoveHelpText;
        ExitButton.MouseExited += OnRemoveHelpText;

        DialogWindow2 = (DialogWindow2)GetNode(nameof(DialogWindow2));

		HelpText = (RichTextLabel)GetNode(nameof(HelpText));
	}

	#endregion


	#region Event Handlers

	private void OnSettingsButton()
	{
		OnMenuChange.Invoke(GGConstants.MenuIndexes.SettingsMenu);
	}


	private void OnResumeButton()
	{
		GameData.Level.TogglePause();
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
        HelpText.Text = content;
    }


    private void OnRemoveHelpText()
    {
        OnSetHelpText(string.Empty);
    }

    #endregion
}
