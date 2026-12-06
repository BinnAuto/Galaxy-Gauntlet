using GalaxyGauntlet.scripts;
using GalaxyGauntlet.scripts.SaveData;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

public partial class TitleMenu2 : Node2D
{
	private Label Version;

	private UIButton NewGameButton;

	private UIButton ContinueButton;

	private UIButton QuickPlayButton;

	private UIButton ArchipelagoButton;

	private UIButton SettingsButton;

	private UIButton ExitButton;

	private DialogWindow2 DialogWindow2;


	#region Delegates and Events

	public delegate void OnMenuChangeHandler(int menuIndex);

	public event OnMenuChangeHandler OnMenuChange = menuIndex => { };

	#endregion


	#region Godot Overrides

	public override void _Ready()
	{
		try
		{
			GGLogger.DebugLogToFile($"Readying {nameof(TitleMenu2)} prefab...");

			Version = (Label)GetNode(nameof(Version));
			Version.Text = $"v{GGConstants.GameVersion.ToRawString()}";

			NewGameButton = (UIButton)GetNode(nameof(NewGameButton));
			NewGameButton.Pressed += OnNewGame;

			ContinueButton = (UIButton)GetNode(nameof(ContinueButton));
			ContinueButton.Pressed += OnContinueGame;
			ContinueButton.Visible = false;

			QuickPlayButton = (UIButton)GetNode(nameof(QuickPlayButton));
			QuickPlayButton.Pressed += OnQuickPlay;

			ArchipelagoButton = (UIButton)GetNode(nameof(ArchipelagoButton));
			ArchipelagoButton.Pressed += OnArchipelago;

			SettingsButton = (UIButton)GetNode(nameof(SettingsButton));
			SettingsButton.Pressed += OnSettings;

			ExitButton = (UIButton)GetNode(nameof(ExitButton));
			ExitButton.Pressed += OnExit;

			DialogWindow2 = (DialogWindow2)GetNode(nameof(DialogWindow2));

			GGLogger.DebugLogToFile($"Successfully readied {nameof(TitleMenu2)} prefab.");
		}
		catch(Exception error)
		{
			GGLogger.LogException($"Error occurred while readying {nameof(TitleMenu2)}", error);
		}
	}

	#endregion


	#region Event Handlers

	private void OnNewGame()
	{
		try
		{
			GGLogger.DebugLogToFile("Starting new game...");

			// Preemptively create Autosave slot
			// TODO: Move this to optimize for larger level sets?
			int levelCount = GalaxyGauntlet.Common.Global.GetLevelList(GameMode.Campaign).Length;
			string levelHash = GetLevelSetHash();
			if (levelCount == 0 || string.IsNullOrEmpty(levelHash))
			{
				DialogWindow2.ClearAllButtonEvents();
				DialogWindow2.ShowDialog("No levels found in level folder", DialogButtonType.OK);
				DialogWindow2.OKButtonPressed += DialogWindow2.HideDialog;
				return;
			}
			SaveSlot autosave = new(GGConstants.SaveSlotNames.Autosave)
			{
				LevelCount = levelCount,
				LevelHash = levelHash
			};

			// Autosave already exists. Prompt user to confirm deletion.
			if (SaveData.SaveSlotExists(GGConstants.SaveSlotNames.Autosave))
			{
				DialogWindow2.ClearAllButtonEvents();
				DialogWindow2.ShowDialog("Starting a new game will delete the existing save data. Do you want to continue?", "Autosave found", DialogButtonType.YesNo);
				DialogWindow2.NoButtonPressed += DialogWindow2.HideDialog;
				DialogWindow2.YesButtonPressed += () =>
				{
					SaveData.WriteSaveSlot(autosave);
					GameData.Level.CurrentLevelIndex = 0;
					OnGoToGameplayScreen(GameMode.Campaign);
				};
				return;
			}

			// Autosave does not exist.
			GGLogger.DebugLogToFile($"Creating {GGConstants.SaveSlotNames.Autosave} save slot...");
			SaveData.WriteSaveSlot(autosave);
			OnGoToGameplayScreen(GameMode.Campaign);
		}
		catch(Exception error)
		{
			GGLogger.LogException("Error occurred while starting new game", error);
		}
	}


	private void OnContinueGame()
	{
		var saveSlot = SaveData.GetSaveSlot(GGConstants.SaveSlotNames.Autosave);
		if(saveSlot is null)
		{
			OnNewGame();
			return;
		}

		// Get level metadata
		string levelHash = GetLevelSetHash();
		int levelCount = GalaxyGauntlet.Common.Global.GetLevelList(GameData.GameMode).Length;
		if (levelCount == 0 || string.IsNullOrEmpty(levelHash))
		{
			DialogWindow2.ClearAllButtonEvents();
			DialogWindow2.ShowDialog("No levels found in level folder", DialogButtonType.OK);
			DialogWindow2.OKButtonPressed += DialogWindow2.HideDialog;
			return;
		}

		// Current level set matches expected values. Continue.
		if(levelHash == saveSlot.LevelHash
			&& levelCount == saveSlot.LevelCount)
		{
			GameData.Level.CurrentLevelIndex = saveSlot.CurrentLevelIndex;
			OnGoToGameplayScreen(GameMode.Campaign);
			return;
		}

		// Prompt user to confirm changes and overwrite save slot data.
		DialogWindow2.ClearAllButtonEvents();
		DialogWindow2.ShowDialog("It looks like the level set has changed since you last saved. Do you want to continue?", DialogButtonType.YesNo);
		DialogWindow2.NoButtonPressed += DialogWindow2.HideDialog;
		DialogWindow2.YesButtonPressed += () =>
		{
			saveSlot.LevelCount = levelCount;
			saveSlot.LevelHash = levelHash;
			SaveData.WriteSaveSlot(saveSlot);
			GameData.Level.CurrentLevelIndex = saveSlot.CurrentLevelIndex;
			OnGoToGameplayScreen(GameMode.Campaign);
		};
	}


	private void OnQuickPlay()
	{
		ToLevelSelect(GameMode.QuickPlay);
	}


	private void OnArchipelago()
	{
		OnMenuChange.Invoke(GGConstants.MenuIndexes.ArchipelagoMenu);
	}


	private void OnSettings()
	{
		OnMenuChange.Invoke(GGConstants.MenuIndexes.SettingsMenu);
	}


	private void OnExit()
	{
		DialogWindow2.ClearAllButtonEvents();
		DialogWindow2.ShowDialog("Are you sure you want to quit?", DialogButtonType.YesNo);
		DialogWindow2.NoButtonPressed += DialogWindow2.HideDialog;
		DialogWindow2.YesButtonPressed += () => GetTree().Quit(0);
	}


	private void OnGoToGameplayScreen(GameMode gameMode)
	{
		GameData.Level.LevelSet = GalaxyGauntlet.Common.Global.GetLevelList(GameData.GameMode);
		GameData.GameMode = gameMode;
		GGLogger.DebugLogToFile("Loading gameplay screen.");
		GetTree().ChangeSceneToFile(GGConstants.ScenePaths.GameplayScreen);
	}


	#endregion


	#region Helper Methods

	private string GetLevelSetHash()
	{
		string[] files = GalaxyGauntlet.Common.Global.GetLevelList(GameData.GameMode);
		if (files.Length == 0)
		{
			DialogWindow2.ClearAllButtonEvents();
			DialogWindow2.ShowDialog("ERROR: No level files found in levels folder.", DialogButtonType.OK);
			DialogWindow2.OKButtonPressed += DialogWindow2.HideDialog;
			return null;
		}

		List<byte> combinedFileData = [];
		foreach (var file in files)
		{
			combinedFileData.AddRange(File.ReadAllBytes(file));
		}
		if (combinedFileData.Count == 0)
		{
			DialogWindow2.ClearAllButtonEvents();
			DialogWindow2.ShowDialog("ERROR: No level files found in levels folder.", DialogButtonType.OK);
			DialogWindow2.OKButtonPressed += DialogWindow2.HideDialog;
			return null;
		}

		SHA256 sha256 = SHA256.Create();
		var hash = SHA256.HashData(combinedFileData.ToArray());
		return hash.Select(e => $"{e:x2}").ToArray().Join("");
	}


	private void ToLevelSelect(GameMode gameMode)
	{
		GameData.GameMode = gameMode;
		GGLogger.DebugLogToFile("Loading level select screen.");
		GetTree().ChangeSceneToFile(GGConstants.ScenePaths.LevelSelect);
	}

	#endregion
}
