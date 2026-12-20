using GalaxyGauntlet.scripts;

public partial class SettingsMenu2 : Node2D
{
	#region Child Nodes

	[Export]
	private UIButton CancelButton;

    [Export]
    private UIButton SaveButton;

    [Export]
    private UISlider WindowSize;

    [Export]
    private UISlider MasterVolume;

    [Export]
    private UISlider MusicVolume;

    [Export]
    private UISlider SoundEffectsVolume;

    [Export]
    private CheckButton DebugLogging;

    [Export]
    private UIButton SFXTestButton;

    [Export]
    private UIButton ReloadCustomContentButton;

    [Export]
    private Label ReloadCustomContentLabel;

    [Export]
    private AudioStreamPlayer2D SFXPlayer;

    [Export]
    private DialogWindow2 DialogWindow2;

	#endregion


	#region Delegates and Events

	public delegate void OnMenuChangeHandler(int menuIndex);

	public event OnMenuChangeHandler OnMenuChange = menuIndex => { };

	#endregion


	private bool _processMasterVolume = false;

	private bool _processMusicVolume = false;

	private bool _processSoundEffectsVolume = false;


	#region Godot Overrides

	public override void _Ready()
	{
		try
		{
			GGLogger.DebugLogToFile($"Readying {nameof(SettingsMenu2)} prefab...");
			GameData.LoadSettings();

			CancelButton.Pressed += OnCancel;

			SaveButton.Pressed += OnSave;

			MasterVolume.LabelText = GameData.Archipelago.InaccessibleAlphabetRandoString("Master Volume");
			MasterVolume.Value = GameData.MasterVolume;
			MasterVolume.DragStarted += () => { _processMasterVolume = true; };
			MasterVolume.DragEnded += () => { _processMasterVolume = false; };
			MasterVolume.ValueChanged += () => { GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.Master, MasterVolume.Value); };

			MusicVolume.LabelText = GameData.Archipelago.InaccessibleAlphabetRandoString("Music Volume");
            MusicVolume.Value = GameData.MusicVolume;
			MusicVolume.DragStarted += () => { _processMusicVolume = true; };
			MusicVolume.DragEnded += () => { _processMusicVolume = false; };
			MusicVolume.ValueChanged += () => { GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.Music, MusicVolume.Value); };

			SoundEffectsVolume.LabelText = GameData.Archipelago.InaccessibleAlphabetRandoString("Sound Effects Volume");
            SoundEffectsVolume.Value = GameData.SFXVolume;
			SoundEffectsVolume.DragStarted += () => { _processSoundEffectsVolume = true; };
			SoundEffectsVolume.DragEnded += () => { _processSoundEffectsVolume = false; };
			SoundEffectsVolume.ValueChanged += () => { GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.SoundEffects, SoundEffectsVolume.Value); };

			SFXTestButton.Pressed += OnSFXTest;

			ReloadCustomContentButton.Pressed += OnReloadCustomContent;

			WindowSize.LabelText = GameData.Archipelago.InaccessibleAlphabetRandoString("Window Size");
            WindowSize.Value = GameData.WindowMagnifier;

			DebugLogging.Text = GameData.Archipelago.InaccessibleAlphabetRandoString("Debug Logging");
			DebugLogging.ButtonPressed = GGLogger.IsInDebugMode;

			GGLogger.DebugLogToFile($"Successfully readied {nameof(SettingsMenu2)} prefab.");
		}
		catch(Exception error)
		{
			GGLogger.LogException($"Error occurred while readying {nameof(SettingsMenu2)}", error);
		}
	}


	public override void _Process(double delta)
	{
		if (_processMasterVolume)
		{
			GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.Master, MasterVolume.Value);
		}
		if (_processMusicVolume)
		{
			GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.Music, MusicVolume.Value);
		}
		if(_processSoundEffectsVolume)
		{
			GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.SoundEffects, SoundEffectsVolume.Value);
		}
	}

	#endregion


	#region Event Handlers

	private void OnCancel()
	{
		GGLogger.DebugLogToFile("Cancelling changes in settings menu.");
		GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.Master, GameData.MasterVolume);
		GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.Music, GameData.MusicVolume);
		GalaxyGauntlet.Common.Global.SetBusVolume(GGConstants.AudioBuses.SoundEffects, GameData.SFXVolume);
		OnMenuChange.Invoke(GGConstants.MenuIndexes.TitleOrPauseMenu);
	}


	private void OnSave()
	{
		try
		{
			GGLogger.DebugLogToFile("Saving settings");
			if(false == ValidateNewScreenSize())
			{
				return;
			}

			GameData.MasterVolume = MasterVolume.Value;
			GameData.MusicVolume = MusicVolume.Value;
			GameData.SFXVolume = SoundEffectsVolume.Value;
			GameData.WindowMagnifier = WindowSize.Value;
			if (DebugLogging.ButtonPressed)
			{
				GGLogger.EnableDebugLogging();
			}
			else
			{
				GGLogger.DisableDebugLogging();
			}
			GameData.SaveSettings();
			OnMenuChange.Invoke(GGConstants.MenuIndexes.TitleOrPauseMenu);
		}
		catch(Exception error)
		{
			GGLogger.LogException("Error occurred while saving settings", error);
		}
	}


	private void OnSFXTest()
	{
		var stream = GameData.CustomContent.GetRandomSoundEffect();
		if(stream is null)
		{
			return;
		}

        SFXPlayer.Stream = stream;
		SFXPlayer.Play();
	}


	private void OnReloadCustomContent()
	{
		ReloadCustomContentLabel.Text = GameData.Archipelago.InaccessibleAlphabetRandoString("Loading content...");
		try
		{
			GameData.CustomContent.ReloadCustomContent();
			ReloadCustomContentLabel.Text = GameData.Archipelago.InaccessibleAlphabetRandoString("Custom content reloaded!");
		}
		catch(Exception error)
		{
			GGLogger.LogException("Error occurred while reloading custom content", error);
			ReloadCustomContentLabel.Text = GameData.Archipelago.InaccessibleAlphabetRandoString("Error");
		}
	}

	#endregion


	private bool ValidateNewScreenSize()
	{
		var newWindowResolution = (int)WindowSize.Value * GameData.InitialWindowResolution;
		var size = DisplayServer.ScreenGetSize((int)DisplayServer.ScreenOfMainWindow);
		bool screenSizeValid = (newWindowResolution.Value.X <= size.X 
			&& newWindowResolution.Value.Y <= size.Y);
		if(false == screenSizeValid)
		{
			DialogWindow2.ClearAllButtonEvents();
			DialogWindow2.ShowDialog("Failed to save settings. The new window dimensions would be larger than this screen!", DialogButtonType.OK);
			DialogWindow2.OKButtonPressed += () =>
			{
				WindowSize.Value = GameData.WindowMagnifier;
				DialogWindow2.Hide();
			};
		}
		return screenSizeValid;
	}
}
