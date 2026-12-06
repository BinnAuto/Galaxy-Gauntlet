using GalaxyGauntlet.scripts;
using GalaxyGauntlet.scripts.SaveData;

public partial class TitleScreen : Node2D
{
	private TitleMenu2 TitleMenu;

	private SettingsMenu2 SettingsMenu;

	private ArchipelagoMenu2 ArchipelagoMenu;

	private int ActiveMenuIndex = 0;

	private readonly Vector2I DefaultScreenSize = new(1152, 648);


	#region Godot Overrides

	public override void _Ready()
	{
		try
		{
			GGLogger.LogToFile($"Readying {nameof(TitleScreen)} scene...");
			GGLogger.Initialize();
			SaveData.Load();
			BuildLocalDirectories();
			GameData.Initialize(DefaultScreenSize);
			SetWindowSize();

			TitleMenu = (TitleMenu2)GetNode(nameof(TitleMenu));
			TitleMenu.OnMenuChange += OnSetMenuIndex;

			SettingsMenu = (SettingsMenu2)GetNode(nameof(SettingsMenu));
			SettingsMenu.OnMenuChange += OnSetMenuIndex;

			ArchipelagoMenu = (ArchipelagoMenu2)GetNode(nameof(ArchipelagoMenu));
			ArchipelagoMenu.OnMenuChange += OnSetMenuIndex;

			GGLogger.DebugLogToFile($"Successfully readied {nameof(TitleScreen)} scene.");
		}
		catch(Exception error)
		{
			GGLogger.LogException($"Error occurred while readying {nameof(TitleScreen)}", error);
		}
	}


	public override void _Process(double delta)
	{
		TitleMenu.Visible = (ActiveMenuIndex == GGConstants.MenuIndexes.TitleOrPauseMenu);
		SettingsMenu.Visible = (ActiveMenuIndex == GGConstants.MenuIndexes.SettingsMenu);
		ArchipelagoMenu.Visible = (ActiveMenuIndex == GGConstants.MenuIndexes.ArchipelagoMenu);
	}

	#endregion


	private static void BuildLocalDirectories()
	{
		GGLogger.DebugLogToFile("Building local directories...");
		Directory.CreateDirectory("./levels");
		Directory.CreateDirectory("./logs");
		GGLogger.DebugLogToFile("Successfully created local directories.");
	}


	private static void SetWindowSize()
	{
		var initialWindowResolution = GameData.InitialWindowResolution;
		var newWindowResolution = (int)GameData.WindowMagnifier * initialWindowResolution.Value;
		GGLogger.DebugLogToFile($"Setting screen size to {newWindowResolution}");
		DisplayServer.WindowSetSize(newWindowResolution);
	}


	private void OnSetMenuIndex(int menuIndex)
	{
		if(ActiveMenuIndex == GGConstants.MenuIndexes.SettingsMenu)
		{
			SetWindowSize();
		}

		ActiveMenuIndex = menuIndex;
		switch(ActiveMenuIndex)
		{
			case GGConstants.MenuIndexes.SettingsMenu:
				SettingsMenu._Ready();
				break;
		}
	}
}
