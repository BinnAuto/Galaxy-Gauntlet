using GalaxyGauntlet.scripts;
using GalaxyGauntlet.scripts.SaveData;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

public partial class TitleMenu : Node
{
	private UIButton NewGameButton;

	private UIButton ContinueButton;

	private UIButton QuickPlayButton;

	private UIButton ArchipelagoButton;

	private UIButton SettingsButton;

	private UIButton ExitButton;

	private DialogWindow2 DialogWindow2;

	private Node2D Archipelago;

	private ArchipelagoConnectForm ArchipelagoConnectForm;

	private Label Version;

	private readonly Vector2I DefaultScreenSize = new(1152, 648);


	#region Godot Overrides

	public override void _Ready()
	{
		try
		{
			GGLogger.LogToFile($"Readying {nameof(TitleMenu)} scene...");
			GGLogger.Initialize();
			BuildLocalDirectories();
			GameData.Initialize(DefaultScreenSize);
			SetWindowSize();

			NewGameButton = (UIButton)GetNode(nameof(NewGameButton));
			NewGameButton.Pressed += OnNewGame;

			ContinueButton = (UIButton)GetNode(nameof(ContinueButton));
			ContinueButton.Pressed += OnContinue;
			ContinueButton.Visible = false;

			QuickPlayButton = (UIButton)GetNode(nameof(QuickPlayButton));
			QuickPlayButton.Pressed += () => ToLevelSelect(GameMode.QuickPlay);

			ArchipelagoButton = (UIButton)GetNode(nameof(ArchipelagoButton));
			ArchipelagoButton.Pressed += () => { Archipelago.Visible = true; };

			SettingsButton = (UIButton)GetNode(nameof(SettingsButton));
			SettingsButton.Pressed += OnSettingsButtonPressed;

			ExitButton = (UIButton)GetNode(nameof(ExitButton));
			ExitButton.Pressed += OnExit;

			DialogWindow2 = (DialogWindow2)GetNode(nameof(DialogWindow2));

			Archipelago = (Node2D)GetNode(nameof(Archipelago));

			ArchipelagoConnectForm = (ArchipelagoConnectForm)Archipelago.GetNode(nameof(ArchipelagoConnectForm));
			ArchipelagoConnectForm.Connected += OnArchipelagoConnected;
			ArchipelagoConnectForm.Cancelled += () => { Archipelago.Visible = false; };

			Version = (Label)GetNode(nameof(Version));
			Version.Text = $"v{GGConstants.GameVersion.ToRawString()}";

			SaveData.Load();
			ContinueButton.Visible = SaveData.SaveSlotExists(GGConstants.SaveSlotNames.Autosave);
            GGLogger.DebugLogToFile($"Successfully readied {nameof(TitleMenu)} scene.");
		}
		catch (Exception error)
		{
			GGLogger.LogException($"Error occurred while readying {nameof(TitleMenu)} scene", error);
		}
	}

	#endregion


	private static void BuildLocalDirectories()
	{
		GGLogger.DebugLogToFile("Building local directories...");
		Directory.CreateDirectory("./levels");
		Directory.CreateDirectory("./logs");
		Directory.CreateDirectory("./custom");
		Directory.CreateDirectory("./custom/music");
		Directory.CreateDirectory("./custom/music/menu");
		Directory.CreateDirectory("./custom/music/level_select");
		Directory.CreateDirectory("./custom/music/game");
		Directory.CreateDirectory("./custom/audio");
        GGLogger.DebugLogToFile("Successfully created local directories.");
	}


	private static void SetWindowSize()
	{
		var initialWindowResolution = GameData.InitialWindowResolution;
		var newWindowResolution = (int)GameData.WindowMagnifier * initialWindowResolution.Value;
		GGLogger.DebugLogToFile($"Setting screen size to {newWindowResolution}");
		DisplayServer.WindowSetSize(newWindowResolution);
	}


	#region Event Handlers

	private void OnNewGame()
	{
		GGLogger.DebugLogToFile("Starting New Game");
		if(false == SaveData.SaveSlotExists(GGConstants.SaveSlotNames.Autosave))
		{
			GGLogger.DebugLogToFile($"Creating {GGConstants.SaveSlotNames.Autosave} save slot");
			SaveSlot autosave = new(GGConstants.SaveSlotNames.Autosave);
			string levelHash = GetLevelSetHash();
			autosave.LevelHash = levelHash;
			SaveData.WriteSaveSlot(autosave);
			OnGoToGameplayScreen(GameMode.Campaign);
			return;
		}

		DialogWindow2.ClearAllButtonEvents();
		DialogWindow2.ShowDialog("Starting a new game will delete the existing save data. Do you want to continue?", "Autosave found", DialogButtonType.YesNo);
		DialogWindow2.NoButtonPressed += DialogWindow2.HideDialog;
		DialogWindow2.YesButtonPressed += () =>
		{
			int levelCount = GalaxyGauntlet.Common.Global.GetLevelList(GameData.GameMode).Length;
			string levelHash = GetLevelSetHash();
			if(levelCount == 0 || string.IsNullOrEmpty(levelHash))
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
			SaveData.WriteSaveSlot(autosave);
			GameData.Level.CurrentLevelIndex = 0;
			OnGoToGameplayScreen(GameMode.Campaign);
		};
	}


	private void OnContinue()
	{
		var saveSlot = SaveData.GetSaveSlot(GGConstants.SaveSlotNames.Autosave);
		string levelHash = GetLevelSetHash();
		int levelCount = GalaxyGauntlet.Common.Global.GetLevelList(GameData.GameMode).Length;
		if (levelCount == 0 || string.IsNullOrEmpty(levelHash))
		{
			DialogWindow2.ClearAllButtonEvents();
			DialogWindow2.ShowDialog("No levels found in level folder", DialogButtonType.OK);
			DialogWindow2.OKButtonPressed += DialogWindow2.HideDialog;
			return;
		}

		if (levelHash == saveSlot.LevelHash && levelCount == saveSlot.LevelCount)
		{
			GameData.Level.CurrentLevelIndex = saveSlot.CurrentLevelNumber;
			OnGoToGameplayScreen(GameMode.Campaign);
			return;
		}

		DialogWindow2.ClearAllButtonEvents();
		DialogWindow2.ShowDialog("It looks like the level set has changed since you last saved. Do you want to continue?", DialogButtonType.YesNo);
		DialogWindow2.NoButtonPressed += DialogWindow2.HideDialog;
		DialogWindow2.YesButtonPressed += () =>
		{
			saveSlot.LevelCount = levelCount;
			saveSlot.LevelHash = levelHash;
			SaveData.WriteSaveSlot(saveSlot);
			GameData.Level.CurrentLevelIndex = saveSlot.CurrentLevelNumber;
			OnGoToGameplayScreen(GameMode.Campaign);
		};
	}


	private void OnArchipelagoConnected()
	{
		Archipelago.Visible = false;
		GameData.GameMode = GameMode.Archipelago;
		string apLevelHash = GameData.Archipelago.GetSlotDataKeyOrDefault(GGConstants.Archipelago.SlotDataKeys.LevelHash, string.Empty);
        GalaxyGauntlet.Common.GGLogger.LogToFile($"APWorld level hash: {apLevelHash}");
		if(string.IsNullOrEmpty(apLevelHash))
		{
			DialogWindow2.ClearAllButtonEvents();
			DialogWindow2.ShowDialog("The current level set cannot be determined to match the given AP world.\nWARNING: This could cause incorrect items to be sent to the server.\nDo you want to continue?", DialogButtonType.YesNo);
			DialogWindow2.YesButtonPressed += () =>
			{
				ToLevelSelect(GameMode.Archipelago);
				DialogWindow2.HideDialog();
			};
			DialogWindow2.NoButtonPressed += async () =>
			{
				await GameData.Archipelago.DisconnectFromServer();
				DialogWindow2.HideDialog();
			};
			return;
		}
		string localLevelHash = GetLevelSetHash();
        GalaxyGauntlet.Common.GGLogger.LogToFile($"Local level hash: {localLevelHash}");
		if (localLevelHash != apLevelHash)
		{
			DialogWindow2.ClearAllButtonEvents();
			DialogWindow2.ShowDialog("The current level set does not seem to match the set used to generate this AP world.\nWARNING: This could cause incorrect items to be sent to the server.\nDo you want to continue?", DialogButtonType.YesNo);
			DialogWindow2.YesButtonPressed += () =>
			{
				ToLevelSelect(GameMode.Archipelago);
				DialogWindow2.HideDialog();
			};
			DialogWindow2.NoButtonPressed += async () =>
			{
				await GameData.Archipelago.DisconnectFromServer();
				DialogWindow2.HideDialog();
			};
			return;
		}

		ToLevelSelect(GameMode.Archipelago);
	}


	private void ToLevelSelect(GameMode gameMode)
	{
		GameData.GameMode = gameMode;
        GGLogger.DebugLogToFile("Loading level select screen.");
        GetTree().ChangeSceneToFile(GGConstants.ScenePaths.LevelSelect);
	}


	private void OnExit()
	{
		GetTree().Quit(0);
	}


	private void OnGoToGameplayScreen(GameMode gameMode)
	{
		GameData.Level.LevelSet = GalaxyGauntlet.Common.Global.GetLevelList(GameData.GameMode);
		GameData.GameMode = gameMode;
        GGLogger.DebugLogToFile("Loading gameplay screen.");
        GetTree().ChangeSceneToFile(GGConstants.ScenePaths.GameplayScreen);
	}


	private void OnSettingsButtonPressed()
	{
		GGLogger.DebugLogToFile("Loading settings menu screen.");
		GetTree().ChangeSceneToFile(GGConstants.ScenePaths.SettingsMenu);
	}

	#endregion


	private string GetLevelSetHash()
	{
		string[] files = GalaxyGauntlet.Common.Global.GetLevelList(GameData.GameMode);
		if(files.Length == 0)
		{
			DialogWindow2.ClearAllButtonEvents();
			DialogWindow2.ShowDialog("ERROR: No level files found in levels folder.", DialogButtonType.OK);
			DialogWindow2.OKButtonPressed += DialogWindow2.HideDialog;
			return null;
		}

		List<byte> combinedFileData = [];
		foreach(var file in files)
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


	private static bool ValidateLevelsForArchipelago()
	{
		string[] files = GalaxyGauntlet.Common.Global.GetLevelList(GameData.GameMode);
		int levelNumber = 1;
		bool isValid = true;
		List<byte> combinedFileData = [];
		foreach (string file in files)
		{
			if(GameData.Archipelago.LevelFilesToIgnore.Any(e => file.EndsWith(e, StringComparison.InvariantCultureIgnoreCase)))
			{
				continue;
			}

			combinedFileData.AddRange(File.ReadAllBytes(file));
			string levelName = LevelLoader.GetLevelName(file);
			string completeLevelLocation = $"Complete Map {levelNumber} - {levelName}";
			long locationId = GameData.Archipelago.GetLocationIdByName(completeLevelLocation);
			if(locationId == -1)
			{
				isValid = false;
			}
		}
		SHA256 sha256 = SHA256.Create();
		var hash = SHA256.HashData(combinedFileData.ToArray());
		string localLevelHash =  hash.Select(e => $"{e:x2}").ToArray().Join("");
		string apLevelHash = GameData.Archipelago.GetSlotDataKeyOrDefault(GGConstants.Archipelago.SlotDataKeys.LevelHash, string.Empty);
		return isValid && (apLevelHash == localLevelHash);
	}
}
