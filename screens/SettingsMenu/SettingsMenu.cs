using GalaxyGauntlet.scripts;

public partial class SettingsMenu : Node
{
	#region Child Nodes

	private UISlider MasterVolume;

	private UISlider MusicVolume;

	private UISlider WindowSize;

	private CheckButton DebugLogging;

	private UIButton CancelButton;

	private UIButton SaveButton;

	private DialogWindow2 DialogWindow2;

	#endregion

	private bool _processMasterVolume = false;

	private bool _processMusicVolume = false;


	#region Godot Overrides

	public override void _Ready()
	{
		try
		{
			GGLogger.LogToFile($"Readying {nameof(SettingsMenu)} scene...");
			GameData.LoadSettings();

			MasterVolume = (UISlider)GetNode(nameof(MasterVolume));
			MasterVolume.Value = GameData.MasterVolume;
			MasterVolume.DragStarted += () => { _processMasterVolume = true; };
			MasterVolume.DragEnded += () => { _processMasterVolume = false; };
			MasterVolume.ValueChanged += () => { GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.Master, MasterVolume.Value); };

			MusicVolume = (UISlider)GetNode(nameof(MusicVolume));
			MusicVolume.Value = GameData.MusicVolume;
			MusicVolume.DragStarted += () => { _processMusicVolume = true; };
			MusicVolume.DragEnded += () => { _processMusicVolume = false; };
			MasterVolume.ValueChanged += () => { GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.Music, MusicVolume.Value); };

			WindowSize = (UISlider)GetNode(nameof(WindowSize));
			WindowSize.Value = GameData.WindowMagnifier;

			DebugLogging = (CheckButton)GetNode(nameof(DebugLogging));
			DebugLogging.ButtonPressed = GGLogger.IsInDebugMode;

			CancelButton = (UIButton)GetNode(nameof(CancelButton));
			CancelButton.Pressed += OnCancelPressed;

			SaveButton = (UIButton)GetNode(nameof(SaveButton));
			SaveButton.Pressed += OnSavePressed;

			DialogWindow2 = (DialogWindow2)GetNode(nameof(DialogWindow2));
			GGLogger.DebugLogToFile($"Successfully readied {nameof(SettingsMenu)} scene.");
		}
		catch(Exception error)
		{
			GGLogger.LogException($"Error occurred while readying {nameof(SettingsMenu)} scene", error);
		}
	}


	public override void _Process(double delta)
	{
		if(_processMasterVolume)
		{
			GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.Master, MasterVolume.Value);
		}
		if (_processMusicVolume)
		{
			GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.Music, MusicVolume.Value);
		}
	}

	#endregion


	#region Event Handlers

	private void OnCancelPressed()
	{
		GGLogger.DebugLogToFile("Cancelling changes in settings menu.");
		GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.Master, GameData.MasterVolume);
		GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.Music, GameData.MusicVolume);
		ExitSettingsMenu();
	}


	private void OnSavePressed()
	{
		GGLogger.DebugLogToFile("Saving settings");
		// Verify new screen size does not exceed monitor size
		var newWindowResolution = (int)WindowSize.Value * GameData.InitialWindowResolution;
		var size = DisplayServer.ScreenGetSize((int)DisplayServer.ScreenOfMainWindow);
		if(newWindowResolution.Value.X > size.X
			|| newWindowResolution.Value.Y > size.Y)
		{
			DialogWindow2.ShowDialog("Failed to save settings. The new window dimensions would be larger than this screen!", DialogButtonType.OK);
			DialogWindow2.OKButtonPressed += () =>
			{
				WindowSize.Value = 1;
				DialogWindow2.Hide();
			};
			return;
		}

		GameData.MasterVolume = MasterVolume.Value;
		GameData.MusicVolume = MusicVolume.Value;
		GameData.WindowMagnifier = WindowSize.Value;
		if(DebugLogging.ButtonPressed)
		{
			GGLogger.EnableDebugLogging();
		}
		else
		{
			GGLogger.DisableDebugLogging();
		}
		GameData.SaveSettings();
		ExitSettingsMenu();
	}


	private void ExitSettingsMenu()
    {
        GGLogger.DebugLogToFile("Exiting Settings menu, loading title menu screen.");
        GetTree().ChangeSceneToFile(GGConstants.ScenePaths.TitleMenu);
	}

	#endregion

}
