using GalaxyGauntlet.scripts;
using System.Linq;
using System.Threading.Tasks;

public partial class LevelSelect : Node2D
{
	private GridContainer GridContainer;

	private UIButton ReloadButton;

	private UIButton BackButton;

	private DialogWindow2 DialogWindow2;

	private LineEdit LevelSearch;

	private Button ButtonRef;

	private Node2D ArchipelagoDisplay;

	private Label TotalScore;

	private Label LevelsCompleted;

	private CheckButton HideCompletedLevels;


    #region Godot Overrides

    public override void _Ready()
	{
		try
		{
			GGLogger.LogToFile($"Readying {nameof(LevelSelect)} scene...");
			Node Control = GetNode(nameof(Control));
			ScrollContainer ScrollContainer = (ScrollContainer)Control.GetNode(nameof(ScrollContainer));
			GridContainer = (GridContainer)ScrollContainer.GetNode(nameof(GridContainer));
			GridContainer.Columns = (GameData.GameMode == GameMode.QuickPlay)
				? 1 : 2;
			LevelSearch = (LineEdit)Control.GetNode(nameof(LevelSearch));
			LevelSearch.TextChanged += OnSearchLevels;

            ButtonRef = (Button)GetNode(nameof(ButtonRef));

			ReloadButton = (UIButton)GetNode(nameof(ReloadButton));
			ReloadButton.Pressed += BuildButtonList;
			
			BackButton = (UIButton)GetNode(nameof(BackButton));
			BackButton.Pressed += async () => await ConfirmToTitleScreen();

			DialogWindow2 = (DialogWindow2)GetNode(nameof(DialogWindow2));
			DialogWindow2.Visible = false;

			ArchipelagoDisplay = (Node2D)GetNode(nameof(ArchipelagoDisplay));

			TotalScore = (Label)ArchipelagoDisplay.GetNode(nameof(TotalScore));

			LevelsCompleted = (Label)ArchipelagoDisplay.GetNode(nameof(LevelsCompleted));

			HideCompletedLevels = (CheckButton)ArchipelagoDisplay.GetNode(nameof(HideCompletedLevels));
			HideCompletedLevels.Toggled += OnHideCompletedLevels;
			HideCompletedLevels.ButtonPressed = true;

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

					button.Text = levelName;
					button.Pressed += () => OnLevelSelect(tempLevel);
					GridContainer.AddChild(button);

					TextureRect levelCompleteIcon = new()
					{
						ExpandMode = TextureRect.ExpandModeEnum.FitWidth,
						StretchMode = TextureRect.StretchModeEnum.Keep,
                        TextureFilter = TextureFilterEnum.Nearest,
                        Texture = GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.NoSprite),
						Name = "Incomplete"
					};

					// Complete texture
					string completeLocation = $"Complete {mapName}";
					if (GameData.Archipelago.HasLocationBeenChecked(completeLocation))
					{
                        levelCompleteIcon.Name = "Complete";
                        levelCompleteIcon.Texture = GameData.CustomContent.SpriteFrames
							.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Exit);
						GameData.Archipelago.NumLevelsCompleted++;
						
						// No Resets texture
						string noResetsLocation = $"{completeLocation} (No Resets)";
						if (GameData.Archipelago.HasLocationBeenChecked(noResetsLocation))
						{
							TextureRect noResetsIcon = new()
							{
								ExpandMode = TextureRect.ExpandModeEnum.FitWidth,
								StretchMode = TextureRect.StretchModeEnum.Keep,
								TextureFilter = TextureFilterEnum.Nearest,
								Texture = GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Player_S)
							};
							levelCompleteIcon.AddChild(noResetsIcon);
						}
					}

					GridContainer.AddChild(levelCompleteIcon);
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
			GD.Print($"New object: {child.GetType().FullName}");
			if(child is not Button levelButton)
			{
				continue;
			}

			GD.Print($"Level name: {levelButton.Text}");
			string levelName = levelButton.Text.Replace(" ", string.Empty);
			bool isVisible = (string.IsNullOrEmpty(searchTerm))
				|| levelName.Contains(searchTerm, StringComparison.InvariantCultureIgnoreCase);
			if(GameData.GameMode == GameMode.Archipelago && hideCompletedLevels)
			{
				var completedTexture = (TextureRect)children[i + 1];
				GD.Print($"Texture name: {completedTexture.Name}");
				isVisible = completedTexture.Name.ToString().StartsWith("Incomplete");
				GD.Print($"Visible: {isVisible}");
            }

            levelButton.Visible = isVisible;
            if (GameData.GameMode == GameMode.Archipelago)
            {
                i++;
                ((Control)children[i]).Visible = isVisible;
            }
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
