using GalaxyGauntlet.scripts;
using GalaxyGauntlet.scripts.SaveData;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

public partial class GameplayScreen : Node
{
	private bool DebugMode = false;

	private MapDisplay2 MapDisplay2;

	private DialogWindow2 DialogWindow2;

	private Label LevelName;

	private Label StepOffset;

	private RichTextLabel HintLabel;

	private Node2D DebugDisplay;

	private Label ChipTick;

	private Label GameTick;

	private Sprite2D AcceptingInput;

	private DigitDisplay ChipCountDisplay;

	private DigitDisplay TimerDisplay;

	private PauseScreen PauseScreen;


	#region Godot Overrides

	public override void _Ready()
	{
		try
		{
			GGLogger.LogToFile($"Readying {nameof(GameplayScreen)} scene...");
			MapDisplay2 = (MapDisplay2)GetNode(nameof(MapDisplay2));

			DialogWindow2 = (DialogWindow2)GetNode(nameof(DialogWindow2));

			LevelName = (Label)GetNode(nameof(LevelName));

			var hud = GetNode("HUD");
			Sprite2D HudSprite = (Sprite2D)GetNode(nameof(HudSprite));
			HudSprite.Texture = GameData.CustomContent.HudTexture;

			StepOffset = (Label)hud.GetNode(nameof(StepOffset));

			HintLabel = (RichTextLabel)hud.GetNode(nameof(HintLabel));
			HintLabel.Visible = false;

			AnimatedSprite2D ChipIcon = (AnimatedSprite2D)hud.GetNode(nameof(ChipIcon));
			ChipIcon.SpriteFrames = GameData.CustomContent.SpriteFrames;
			ChipIcon.Frame = GGConstants.SpriteFrameIndexes.Chip;

			ChipCountDisplay = (DigitDisplay)hud.GetNode(nameof(ChipCountDisplay));

			AnimatedSprite2D TimerIcon = (AnimatedSprite2D)hud.GetNode(nameof(TimerIcon));
			TimerIcon.SpriteFrames = GameData.CustomContent.SpriteFrames;
			TimerIcon.Frame = GGConstants.SpriteFrameIndexes.TimeToggle;
			
			TimerDisplay = (DigitDisplay)hud.GetNode(nameof(TimerDisplay));

			PauseScreen = (PauseScreen)GetNode(nameof(PauseScreen));
			PauseScreen.OnExit += async () => await OnExit();
			PauseScreen.OnRestart += RestartLevel;

			GameData.LoadCurrentLevel();
			HintLabel.Text = GameData.Archipelago.AlphabetRandoString(GameData.Level.Hint);
			GameData.Level.Timer = GameData.Map.TimeLimit + 0.99999;
			UpdateLabels();

			DebugDisplay = (Node2D)GetNode(nameof(DebugDisplay));
			ChipTick = (Label)DebugDisplay.GetNode(nameof(ChipTick));
			GameTick = (Label)DebugDisplay.GetNode(nameof(GameTick));
			AcceptingInput = (Sprite2D)DebugDisplay.GetNode(nameof(AcceptingInput));
			GGLogger.DebugLogToFile($"Successfully readied {nameof(GameplayScreen)} scene.");
		}
		catch (Exception e)
		{
			GGLogger.LogException($"Error readying {nameof(GameplayScreen)}", e);
		}
	}


	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("level_reset"))
		{
			RestartLevel();
			return;
		}
		if (Input.IsActionJustPressed("player_pause"))
		{
			if(false == DialogWindow2.Visible)
			{
				GameData.Level.TogglePause();
			}
		}
		if(Input.IsActionJustPressed("debug_logging"))
		{
			GGLogger.ToggleDebugLogging();
		}

		PauseScreen.Visible = GameData.Level.IsPaused;
		GameData.Level.ConfusionTimer = Mathf.Max(GameData.Level.ConfusionTimer - delta, 0);
		CheckForInitialPlayerInput();
		if(GameData.Level.ProcessMobs)
		{
			UpdateDebugUI();
			CheckPlayerStatus();
			UpdateTimer(delta);
			UpdateLabels();
			if(false == DialogWindow2.Visible && false == string.IsNullOrEmpty(GameData.Level.DeathMessage))
			{
				OnPlayerDeath();
			}
			CheckForDispatchMessages();
		}
	}

	#endregion


	private void UpdateDebugUI()
	{
		if(false == DebugMode)
		{
			DebugDisplay.Visible = false;
			return;
		}

		DebugDisplay.Visible = true;
		ChipTick.Text = $"Chip Tick: {GameData.Level.ChipTick}";
		GameTick.Text = $"Game Tick: {GameData.Level.CurrentTick}";
		AcceptingInput.Modulate = (GameData.Level.ChipTick >= 3)
			? Godot.Color.Color8(0, 200, 0)
			: Godot.Color.Color8(200, 0, 0);
	}


	private void UpdateLabels()
	{
		LevelName.Text = GameData.Archipelago.AlphabetRandoString(GameData.Level.Name);

		int chipsRemaining = Mathf.Max(GameData.Level.ChipsRequired - GameData.Level.ChipsCollected, 0);
		ChipCountDisplay.SetValue(chipsRemaining);

		int? timer = (GameData.Map.TimeLimit == 0)
			? null
			: (int)GameData.Level.Timer;
		TimerDisplay.SetValue(timer);

		StepOffset.Text = GameData.Level.SteppingOffset switch
		{
			0 => "Odd",
			1 => "O+1",
			2 => "O+2",
			3 => "O+3",
			5 => "E+1",
			6 => "E+2",
			7 => "E+3",
			_ => string.Empty,
		};

		var currentTile = GameData.Map.GetTile2(GameData.Level.PlayerCoordinate);
		HintLabel.Visible = (currentTile is HintTile2);
		if(currentTile is HintTile2)
		{
			HintLabel.Text = GameData.Archipelago.AlphabetRandoString(GameData.Level.Hint);
			GameData.Archipelago.SendHintFromHintPanel();
		}
	}


	private void UpdateTimer(double delta)
	{
		if(GameData.Map.TimeLimit < 0)
		{
			return;
		}

		if(GameData.Level.TimerEnabled)
		{
			GameData.Level.Timer -= delta;
		}
		if(GameData.Level.Timer < 0)
		{
			GameData.Level.Timer = 0;
		}
		if(GameData.Map.TimeLimit != 0 && GameData.Level.Timer <= 0 && false == DialogWindow2.Visible)
		{
			GameData.Map.PlaySoundEffect(GameData.Level.PlayerCoordinate, GGConstants.SoundEffects.OutOfTime);
			GameData.Level.DeathMessage = GGConstants.DeathMessages.OutOfTime;
			OnPlayerDeath();
		}
	}


	private void CheckForInitialPlayerInput()
	{
		if(GameData.Level.ProcessMobs || !GameData.Level.AcceptingPlayerInput)
		{
			return;
		}
		if(false == string.IsNullOrEmpty(GameData.Level.DeathMessage))
		{
			return;
		}

		if(Input.IsActionJustPressed("step_increment"))
		{
			GameData.Level.SteppingOffset = (GameData.Level.SteppingOffset + 1) % 8;
			GGLogger.DebugLogToFile($"Stepping offset incremented to {GameData.Level.SteppingOffset}.");
		}
		else if(Input.IsActionJustPressed("step_toggle"))
		{
			GameData.Level.SteppingOffset = GameData.Level.SteppingOffset >= 4
				? 0 : 4;
			GGLogger.DebugLogToFile($"Stepping offset changed to {GameData.Level.SteppingOffset}.");
		}

		Vector2I input = GameData.GetPlayerInput();
		if(input != Vector2.Zero)
		{
			GGLogger.DebugLogToFile("First input detected. Level has begun.");
			GameData.Level.ProcessMobs = true;
			GameData.Level.TimerEnabled = true;
		}
	}


	private void CheckPlayerStatus()
	{
		if(false == GameData.Level.ProcessMobs)
		{
			return;
		}

		var currentTile = GameData.Map.GetTile2(GameData.Level.PlayerCoordinate);
		if (currentTile is ExitTile2) // It is assumed that a socket is blocking the exit, enforcing a chip requirement
		{
			GameData.Map.PlaySoundEffect(currentTile.Coordinate
				, GGConstants.SoundEffects.Win
				, GGConstants.SoundEffects.Exit);
			GameData.OnLevelComplete();
			DialogWindow2.ClearAllButtonEvents();
			string dialogText = GetLevelScoreMessage();
			DialogWindow2.ShowDialog(dialogText, DialogButtonType.OK);
			DialogWindow2.OKButtonPressed += OnLevelComplete;
		}
	}


	private void OnPlayerDeath()
	{
		GGLogger.LogToAll("Player has died.");
		GameData.OnPlayerDeath();
		DialogWindow2.ClearAllButtonEvents();
		DialogWindow2.ShowDialog(GameData.Level.DeathMessage, DialogButtonType.OK);
		if(GameData.Level.DeathMessage == GGConstants.DeathMessages.ArchipelagoDisconnect)
		{
			DialogWindow2.OKButtonPressed += async () => await OnExitToTitleScreen();
		}
		else
		{
			DialogWindow2.OKButtonPressed += RestartLevel;
		}
		GameData.Archipelago.IsProcessingDeathLink = false;
	}


	private void OnLevelComplete()
	{
		DialogWindow2.HideDialog();
		switch(GameData.GameMode)
		{
			case GameMode.Campaign:
				var gameComplete = GameData.Level.OnNextLevel();
				if(gameComplete)
				{
					OnGameComplete();
					return;
				}

				MapDisplay2.ClearChildren();
				GameData.LoadCurrentLevel();
				break;

			case GameMode.Archipelago:
				var nextLevelFound = GameData.Level.OnNextLevel();
				if (nextLevelFound)
				{
					MapDisplay2.ClearChildren();
					GameData.LoadCurrentLevel();
					return;
				}

				GGLogger.LogToFile("Loading level select screen.");
				GetTree().ChangeSceneToFile(GGConstants.ScenePaths.LevelSelect);
				break;

			case GameMode.QuickPlay:
				GGLogger.LogToFile("Loading level select screen.");
				GetTree().ChangeSceneToFile(GGConstants.ScenePaths.LevelSelect);
				break;
		}
	}


	private void OnGameComplete()
	{
		GGLogger.LogToAll("Campaign has been completed.");
		DialogWindow2.ClearAllButtonEvents();
		DialogWindow2.ShowDialog("Complete!", DialogButtonType.OK);
		SaveData.DeleteSaveSlot(GGConstants.SaveSlotNames.Autosave);
		DialogWindow2.OKButtonPressed += async () => await OnExit();
	}


	private void RestartLevel()
	{
		GGLogger.LogToFile("Restarting level.");
		DialogWindow2.HideDialog();
		MapDisplay2.ClearChildren();
		GameData.Level.RestartCount++;
		GameData.LoadCurrentLevel();
	}


	private async Task OnExit()
	{
		DialogWindow2.HideDialog();
		switch (GameData.GameMode)
		{
			case GameMode.Campaign:
				await OnExitToTitleScreen();
				break;

			case GameMode.QuickPlay:
			case GameMode.Archipelago:
				GGLogger.LogToFile("Loading level select screen.");
				GetTree().ChangeSceneToFile(GGConstants.ScenePaths.LevelSelect);
				break;
		}
	}


	private async Task OnExitToTitleScreen()
	{
		await GameData.Archipelago.DisconnectFromServer();
		DialogWindow2.HideDialog();
		GGLogger.LogToFile("Loading title menu screen.");
		GetTree().ChangeSceneToFile(GGConstants.ScenePaths.TitleScreen);
	}


	private static string GetLevelScoreMessage()
	{
		string result = GameData.Level.RestartCount switch
		{
			0 => "Yowser! First Try!",
			1 or 2 => "Go Bit Buster!",
			3 or 4 => "Finished! Good Work!",
			_ => "At last! You did it!"
		};
		int timeBonus = GameData.Map.TimeLimit == 0
			? 0 : (int)GameData.Level.Timer * 10;
		int levelBonus = 500 * (GameData.Level.CurrentLevelIndex + 1);
		levelBonus = (int)(levelBonus * Mathf.Pow(0.8f, GameData.Level.RestartCount));
		levelBonus = Mathf.Max(levelBonus, 500);

		switch(GameData.GameMode)
		{
			case GameMode.Archipelago:
			case GameMode.Campaign:
				string saveSlotName = (GameData.GameMode == GameMode.Archipelago)
					? GGConstants.SaveSlotNames.Archipelago
					: GGConstants.SaveSlotNames.Autosave;
				var saveSlot = SaveData.GetSaveSlot(saveSlotName);
				if(false == saveSlot.HighScores.ContainsKey(GameData.Level.CurrentLevelIndex))
				{
					saveSlot.HighScores[GameData.Level.CurrentLevelIndex] = 0;
				}
				if(timeBonus + levelBonus > saveSlot.HighScores[GameData.Level.CurrentLevelIndex])
				{
					result += $"\nYou have a new high score!";
					saveSlot.HighScores[GameData.Level.CurrentLevelIndex] = timeBonus + levelBonus;
				}
				SaveData.WriteSaveSlot(saveSlot);

				result += $"\nTime Bonus: {timeBonus}";
				result += $"\nLevel Bonus: {levelBonus}";
				result += $"\nLevel Score: {timeBonus + levelBonus}";
				result += $"\nTotal Score: {saveSlot.HighScores.Sum(e => e.Value)}";
				if(GameData.GameMode == GameMode.Archipelago)
				{
					string saveSlotJson = JsonSerializer.Serialize(saveSlot);
					GameData.Archipelago.SetDataStorageKey(GGConstants.Archipelago.DataStorageKeys.SaveData, saveSlotJson);
				}
				break;

			case GameMode.QuickPlay:
				result += $"\nTime Bonus: {timeBonus}";
				result += $"\nLevel Bonus: {levelBonus}";
				result += $"\nLevel Score: {timeBonus + levelBonus}";
				break;
		}

		return result;
	}


	private void CheckForDispatchMessages()
	{
		if(GameData.Level.DispatchMessages.Count == 0)
		{
			GameData.Level.AcceptingPlayerInput = true;
			return;
		}

		if(DialogWindow2.Visible)
		{
			return;
		}

		GameData.Level.AcceptingPlayerInput = false;
		DialogWindow2.ClearAllButtonEvents();
		string message = GameData.Level.DispatchMessages[0];
		DialogWindow2.ShowDialog(message, DialogButtonType.OK);
		DialogWindow2.OKButtonPressed += () =>
		{
			GameData.Level.DispatchMessages.RemoveAt(0);
			DialogWindow2.HideDialog();
		};
	}
}
