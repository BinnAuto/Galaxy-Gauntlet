using GalaxyGauntlet.scripts;

public partial class SettingsMenu : Node
{
	#region Child Nodes

	private UISlider MasterVolume;

	private UISlider MusicVolume;

	private UISlider SoundEffectsVolume;

    private UISlider WindowSize;

	private CheckButton DebugLogging;

	private UIButton CancelButton;

	private UIButton SaveButton;

	private UIButton SFXTestButton;

    private DialogWindow2 DialogWindow2;

	private AudioStreamPlayer2D SFXTest;

    #endregion

    private bool _processMasterVolume = false;

	private bool _processMusicVolume = false;

	private bool _processSoundEffectsVolume = false;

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

			SoundEffectsVolume = (UISlider)GetNode(nameof(SoundEffectsVolume));
			SoundEffectsVolume.Value = GameData.SFXVolume;
			SoundEffectsVolume.DragStarted += () => { _processSoundEffectsVolume = true; };
            SoundEffectsVolume.DragEnded += () => { _processSoundEffectsVolume = false; };
			SoundEffectsVolume.ValueChanged += () => { GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.SoundEffects, SoundEffectsVolume.Value); };

			SFXTestButton = (UIButton)GetNode(nameof(SFXTestButton));
			SFXTestButton.Pressed += OnSFXTestPressed;

            WindowSize = (UISlider)GetNode(nameof(WindowSize));
			WindowSize.Value = GameData.WindowMagnifier;

			DebugLogging = (CheckButton)GetNode(nameof(DebugLogging));
			DebugLogging.ButtonPressed = GGLogger.IsInDebugMode;

			CancelButton = (UIButton)GetNode(nameof(CancelButton));
			CancelButton.Pressed += OnCancelPressed;

			SaveButton = (UIButton)GetNode(nameof(SaveButton));
			SaveButton.Pressed += OnSavePressed;

			DialogWindow2 = (DialogWindow2)GetNode(nameof(DialogWindow2));

			SFXTest = (AudioStreamPlayer2D)GetNode(nameof(SFXTest));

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


	private void OnSFXTestPressed()
    {
        string audioDirectory = "./custom/audio";
        string[] files = Directory.GetFiles(audioDirectory, $"*.mp3");
        if (files.Length == 0)
        {
            return;
        }

        RandomNumberGenerator rng = new();
        string file = files[rng.RandiRange(0, files.Length - 1)];
        byte[] fileBytes = File.ReadAllBytes(file);
        AudioStreamMP3 stream = new()
        {
            Data = fileBytes,
            Loop = false
        };
        SFXTest.Stream = stream;
        SFXTest.Play();
    }


	private void ExitSettingsMenu()
    {
        GGLogger.DebugLogToFile("Exiting Settings menu, loading title menu screen.");
        GetTree().ChangeSceneToFile(GGConstants.ScenePaths.TitleMenu);
	}

	#endregion

}
