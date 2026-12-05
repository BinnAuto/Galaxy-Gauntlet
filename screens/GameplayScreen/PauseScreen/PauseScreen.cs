using GalaxyGauntlet.scripts;

public partial class PauseScreen : Node2D
{
	#region Child Nodes

	private PauseMenu PauseMenu;

	private SettingsMenu2 SettingsMenu;

	#endregion


	#region Delegates and Events

	public delegate void OnExitHandler();

	public event OnExitHandler OnExit = () => { };

    public delegate void OnRestartHandler();

    public event OnRestartHandler OnRestart = () => { };

    #endregion

    private int ActiveMenuIndex;


	#region Godot Overrides

	public override void _Ready()
	{
		try
		{
			GGLogger.DebugLogToFile($"Readying {nameof(PauseScreen)} prefab...");
			PauseMenu = (PauseMenu)GetNode(nameof(PauseMenu));
			PauseMenu.OnMenuChange += OnSetMenuIndex;
			PauseMenu.OnRestart += OnRestartLevel;
			PauseMenu.OnExit += OnExitLevel;

			SettingsMenu = (SettingsMenu2)GetNode(nameof(SettingsMenu));
			SettingsMenu.OnMenuChange += OnSetMenuIndex;
            GGLogger.DebugLogToFile($"Successfully readied {nameof(PauseScreen)} prefab.");
        }
        catch (Exception e)
        {
            GGLogger.LogException($"Error readying {nameof(PauseScreen)}", e);
        }
    }


	public override void _Process(double delta)
	{
		PauseMenu.Visible = (ActiveMenuIndex == GGConstants.MenuIndexes.TitleOrPauseMenu);
		SettingsMenu.Visible = (ActiveMenuIndex == GGConstants.MenuIndexes.SettingsMenu);
	}

	#endregion

	private void OnSetMenuIndex(int menuIndex)
	{
		ActiveMenuIndex = menuIndex;
		switch (ActiveMenuIndex)
		{
			case GGConstants.MenuIndexes.SettingsMenu:
				SettingsMenu._Ready();
				break;
		}
	}


	private void OnRestartLevel()
	{
		GameData.Level.TogglePause();
		OnRestart.Invoke();
	}


	private void OnExitLevel()
	{
		GameData.Level.TogglePause();
		OnExit.Invoke();
	}
}
