using GalaxyGauntlet.scripts;
using System.Linq;
using System.Threading.Tasks;

public partial class LevelSelect : Node2D
{
	[Export]
	private GridContainer GridContainer;

    [Export]
    private UIButton ReloadButton;

    [Export]
    private UIButton BackButton;

    [Export]
    private UIButton AlphabetGoalButton;

    [Export]
    private DialogWindow2 DialogWindow2;

    [Export]
    private LineEdit LevelSearch;

    [Export]
    private Button ButtonRef;

    [Export]
    private Node2D ArchipelagoDisplay;

    [Export]
    private Label TotalScoreLabel;

    [Export]
    private Label TotalScore;

    [Export]
    private Label LevelsCompletedLabel;

    [Export]
    private Label LevelsCompleted;

    [Export]
    private Label UnlockedItems;

    [Export]
    private Label IncomingItems;

    [Export]
    private CheckButton HideCompletedLevels;


    #region Godot Overrides

    public override void _Ready()
	{
		try
		{
			GGLogger.LogToFile($"Readying {nameof(LevelSelect)} scene...");
			
			LevelSearch.PlaceholderText = "🔍" + GameData.Archipelago.AlphabetRandoString(" Search levels");
			LevelSearch.TextChanged += OnSearchLevels;

            ReloadButton.ButtonText = GameData.Archipelago.InaccessibleAlphabetRandoString("Reload Levels");
			ReloadButton.Pressed += BuildButtonList;
			
			BackButton.ButtonText = GameData.Archipelago.InaccessibleAlphabetRandoString("Back");
			BackButton.Pressed += async () => await ConfirmToTitleScreen();

			DialogWindow2.Visible = false;

			TotalScoreLabel.Text = GameData.Archipelago.AlphabetRandoString("Total Score");

            LevelsCompletedLabel.Text = GameData.Archipelago.AlphabetRandoString("Levels Completed");

            AlphabetGoalButton.ButtonText = GameData.Archipelago.InaccessibleAlphabetRandoString("View Alphabet Goal");
			AlphabetGoalButton.Pressed += OnShowAlphabetGoal;
			AlphabetGoalButton.Visible = false == string.IsNullOrEmpty(GameData.Archipelago.AlphabetGoal);

            HideCompletedLevels.Text = GameData.Archipelago.AlphabetRandoString("Hide Completed Levels");
			HideCompletedLevels.Toggled += OnHideCompletedLevels;
			HideCompletedLevels.ButtonPressed = true;

			UnlockedItems.Text = GameData.Archipelago.AlphabetRandoString("Unlocked Items");

			IncomingItems.Text = GameData.Archipelago.AlphabetRandoString("Incoming Items");

            BuildButtonList();

			ArchipelagoDisplay.Visible = false;
			if (GameData.GameMode == GameMode.Archipelago)
			{
				ArchipelagoDisplay.Visible = true;
				TotalScore.Text = GameData.Archipelago.CurrentTotalScore.ToString("N0");
				if(GameData.Archipelago.ScoreGoal != 0)
				{
					TotalScore.Text += $" ({GameData.Archipelago.ScoreGoal:N0})";
				}
				LevelsCompleted.Text = GameData.Archipelago.NumLevelsCompleted.ToString("N0");
				if(GameData.Archipelago.LevelCompletionGoal!= 0)
				{
					LevelsCompleted.Text += $" ({GameData.Archipelago.LevelCompletionGoal:N0})";
				}
			}
			GGLogger.DebugLogToFile($"Successfully readied {nameof(LevelSelect)} scene.");
		}
		catch(Exception error)
        {
            GGLogger.LogException($"Error occurred while readying {nameof(LevelSelect)} scene", error);
        }
	}


    public override void _Process(double delta)
    {
		if (GameData.Level.DeathMessage == GGConstants.DeathMessages.ArchipelagoDisconnect)
		{
			GameData.Level.DeathMessage = string.Empty;
			DialogWindow2.ClearAllButtonEvents();
			DialogWindow2.ShowDialog(GGConstants.DeathMessages.ArchipelagoDisconnect, DialogButtonType.OK);
			DialogWindow2.OKButtonPressed += async () => {
                await GameData.Archipelago.DisconnectFromServer();
                ToTitleScreen();
			};
        }
    }

	#endregion


	private void BuildButtonList()
	{
		try
		{
			GGLogger.DebugLogToFile("Loading level list...");
			foreach (var child in GridContainer.GetChildren())
			{
				GridContainer.RemoveChild(child);
				child.QueueFree();
			}
			GameData.Archipelago.NumLevelsCompleted = 0;
			GameData.Level.LevelSet = GalaxyGauntlet.Common.Global.GetLevelList(GameData.GameMode);
			if (GameData.GameMode == GameMode.Archipelago)
			{
				string[] levelIgnores = GameData.Archipelago.GetSlotDataKeyOrDefault(GGConstants.Archipelago.SlotDataKeys.IgnoreLevelFiles, string.Empty).Split('|');
				GameData.Level.LevelSet = GameData.Level.LevelSet
					.Where(e => false == levelIgnores
						.Any(f => e.EndsWith(f, StringComparison.InvariantCultureIgnoreCase)))
					.ToArray();
			}
			GGLogger.LogToFile($"{GameData.Level.LevelSet.Length} level file(s) found");
			int levelIndex = 0;
			foreach (string file in GameData.Level.LevelSet)
			{
				int tempLevel = levelIndex;
				string levelName = LevelLoader.GetLevelName(file);
				if (string.IsNullOrEmpty(levelName))
				{
					continue;
				}

				levelIndex++;
				Button button = (Button)ButtonRef.Duplicate();
				if (GameData.GameMode == GameMode.QuickPlay)
				{
					button.Text = levelName;
					button.Pressed += () => OnLevelSelect(tempLevel);
					GridContainer.AddChild(button);
					continue;
				}

				if (GameData.GameMode == GameMode.Archipelago)
				{
					string mapName = $"Map {levelIndex} - {levelName}";
					if (false == GameData.Archipelago.PlayerReceivedItem(mapName))
					{
						continue;
					}

					button.Text = GameData.Archipelago.AlphabetRandoString(levelName);
					button.Pressed += () => OnLevelSelect(tempLevel);

                    // Complete texture
                    string completeLocation = $"Complete {mapName}";
					if (GameData.Archipelago.HasLocationBeenChecked(completeLocation))
					{
						button.Icon = GameData.CustomContent.SpriteFrames
							.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Exit);
						GameData.Archipelago.NumLevelsCompleted++;
						
						// No Resets texture
						string noResetsLocation = $"{completeLocation} (No Resets)";
						if (GameData.Archipelago.HasLocationBeenChecked(noResetsLocation))
                        {
                            button.Icon = GameData.CustomContent.SpriteFrames
                                .GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Player_S);
						}
                    }
                    GridContainer.AddChild(button);
                }
			}
			if (GameData.GameMode == GameMode.Archipelago)
			{
				GameData.Archipelago.CheckForGoal();
			}
			FilterLevels();
		}
		catch(Exception error)
		{
			GGLogger.LogException("Error occurred while loading level list", error);
		}
	}


	private void OnLevelSelect(int levelIndex)
	{
		GGLogger.DebugLogToFile($"Level index {levelIndex} selected.");
		GameData.Level.CurrentLevelIndex = levelIndex;
		GameData.Level.RestartCount = 0;
		GameData.Level.Reset();
        GGLogger.LogToFile("Loading gameplay screen.");
        GetTree().ChangeSceneToFile(GGConstants.ScenePaths.GameplayScreen);
	}


	private void OnSearchLevels(string _)
	{
		FilterLevels();
    }


	private void OnHideCompletedLevels(bool _)
	{
		FilterLevels();
	}


	private void OnShowAlphabetGoal()
	{
		DialogWindow2.ClearAllButtonEvents();
		bool realAccessibleRando = GameData.Archipelago.AccessibleAlphabetRando;
		GameData.Archipelago.AccessibleAlphabetRando = false;
		int alphabetGoalChars = GameData.Archipelago.AlphabetGoal.Replace(" ", string.Empty).Length;
		int currentValueChars = GameData.Archipelago.AlphabetRandoString(GameData.Archipelago.AlphabetGoal).Replace(" ", string.Empty).Length;
        DialogWindow2.ShowDialog($"{GameData.Archipelago.AlphabetGoal} ({currentValueChars} / {alphabetGoalChars})", DialogButtonType.OK);
		GameData.Archipelago.AccessibleAlphabetRando = realAccessibleRando;
		DialogWindow2.OKButtonPressed += DialogWindow2.HideDialog;
	}


	private void FilterLevels()
	{
		string searchTerm = LevelSearch.Text.Replace(" ", string.Empty);
		bool hideCompletedLevels = false;
		if(GameData.GameMode == GameMode.Archipelago)
		{
            hideCompletedLevels = HideCompletedLevels.ButtonPressed;
		}

		var children = GridContainer.GetChildren();
		for(int i = 0; i < children.Count; i++)
		{
			var child = children[i];
			if(child is not Button levelButton)
			{
				continue;
			}

			string levelName = levelButton.Text.Replace(" ", string.Empty);
			bool isVisible = (string.IsNullOrEmpty(searchTerm))
				|| levelName.Contains(searchTerm, StringComparison.InvariantCultureIgnoreCase);
			if(GameData.GameMode == GameMode.Archipelago && hideCompletedLevels)
			{
				isVisible = levelButton.Icon == null;
            }

            levelButton.Visible = isVisible;
        }
	}


	private async Task ConfirmToTitleScreen()
	{
		if(GameData.GameMode == GameMode.QuickPlay)
        {
			ToTitleScreen();
			return;
		}

		// Archipelago logic
		DialogWindow2.ClearAllButtonEvents();
		DialogWindow2.ShowDialog("Are you sure you want to disconnect from the Archipelago server?", DialogButtonType.YesNo);
		DialogWindow2.YesButtonPressed += async () =>
		{
			await GameData.Archipelago.DisconnectFromServer();
			ToTitleScreen();
		};
		DialogWindow2.NoButtonPressed += DialogWindow2.HideDialog;
	}


	private void ToTitleScreen()
    {
        GGLogger.LogToFile("Loading title menu screen.");
        GetTree().ChangeSceneToFile(GGConstants.ScenePaths.TitleScreen);
    }
}
