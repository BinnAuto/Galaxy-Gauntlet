using GalaxyGauntlet.scripts;
using System.Diagnostics;

public partial class ArchipelagoSettingsForm : Node2D
{
	private const string OutputRelativePath = "./output";


	#region Child Nodes

	[Export]
	private UIButton CreateButton;

    [Export]
    private UIButton OutputButton;

    [Export]
    private UIButton CancelButton;

    [Export]
    private LineEdit SlotNameInput;

    [Export]
    private LineEdit GameNameInput;

    [Export]
    private SpinBox ScoreGoalInput;

    [Export]
    private SpinBox LevelCompletionGoalInput;

    [Export]
    private CheckButton AddAlphabetItemsInput;

    [Export]
    private CheckButton AccessibleMenusInput;
	
	[Export]
	private LineEdit AlphabetGoalInput;

    [Export]
    private SpinBox ChipLocationsPerLevelInput;

    [Export]
    private OptionButton ChipLocationDisplayInput;

    [Export]
    private OptionButton PlayerSpriteInput;

    [Export]
    private SpinBox PropOfFillerAsItemsInput;

    [Export]
    private SpinBox PropOfFillerAsTrapsInput;

    [Export]
    private SpinBox DLSendProbabilityInput;

    [Export]
    private SpinBox DLReceiveProbabilityInput;

    [Export]
    private OptionButton CruelTimeItemsInput;

    [Export]
    private CheckButton ShuffleEnemySpritesInput;

    [Export]
    private RichTextLabel HelpText;

    [Export]
    private DialogWindow2 DialogWindow2;

	#endregion


	#region Delegates and Events

	public delegate void OnCancelHandler();

	public event OnCancelHandler Cancelled = () => { };

	#endregion


	#region Godot Overrides

	public override void _Ready()
	{
		try
		{
			GGLogger.DebugLogToFile($"Readying {nameof(ArchipelagoSettingsForm)} prefab...");

			CreateButton.Hovered += () => OnSetHelpText(GGConstants.HelpText.ArchipelagoSettingsCreateYAMLButton);
			CreateButton.MouseExited += OnRemoveHelpText;
			CreateButton.Pressed += OnCreateSettings;

			OutputButton.Hovered += () => OnSetHelpText(GGConstants.HelpText.ArchipelagoSettingsOutputButton);
			OutputButton.MouseExited += OnRemoveHelpText;
			OutputButton.Pressed += OnGoToOutputFolder;

			CancelButton.Hovered += () => OnSetHelpText(GGConstants.HelpText.ArchipelagoSettingsCancelButton);
			CancelButton.MouseExited += OnRemoveHelpText;
			CancelButton.Pressed += OnCancel;

			SlotNameInput.FocusEntered += () => OnSetHelpText(GGConstants.HelpText.SlotName);
			SlotNameInput.FocusExited += OnRemoveHelpText;

			GameNameInput.FocusEntered += () => OnSetHelpText(GGConstants.HelpText.GameName);
			GameNameInput.FocusExited += OnRemoveHelpText;

			ScoreGoalInput.GetLineEdit().FocusEntered += () => OnSetHelpText(GGConstants.HelpText.ScoreGoal);
			ScoreGoalInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			LevelCompletionGoalInput.GetLineEdit().FocusEntered += () => OnSetHelpText(GGConstants.HelpText.LevelCompletionGoal);
			LevelCompletionGoalInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			AddAlphabetItemsInput.FocusEntered += () => OnSetHelpText(GGConstants.HelpText.AddAlphabetItems);
			AddAlphabetItemsInput.FocusExited += OnRemoveHelpText;

			AccessibleMenusInput.FocusEntered += () => OnSetHelpText(GGConstants.HelpText.AccessibleMenus);
			AccessibleMenusInput.FocusExited += OnRemoveHelpText;

			AlphabetGoalInput.FocusEntered += () => OnSetHelpText(GGConstants.HelpText.AlphabetGoal);
			AlphabetGoalInput.FocusExited += OnRemoveHelpText;

            ChipLocationsPerLevelInput.GetLineEdit().FocusEntered += () => OnSetHelpText(GGConstants.HelpText.ChipLocationsPerLevel);
			ChipLocationsPerLevelInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			ChipLocationDisplayInput.FocusEntered += () => OnSetHelpText(GGConstants.HelpText.ChipLocationDisplay);
			ChipLocationDisplayInput.FocusExited += OnRemoveHelpText;
			BuildChipLocationDisplayOptions();

			PlayerSpriteInput.FocusEntered += () => OnSetHelpText(GGConstants.HelpText.PlayerSprite);
			PlayerSpriteInput.FocusExited += OnRemoveHelpText;
			BuildPlayerSpriteOptions();

			PropOfFillerAsItemsInput.GetLineEdit().FocusEntered += () => OnSetHelpText(GGConstants.HelpText.PropFillerAsItems);
			PropOfFillerAsItemsInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			PropOfFillerAsTrapsInput.GetLineEdit().FocusEntered += () => OnSetHelpText(GGConstants.HelpText.PropFillerAsTraps);
			PropOfFillerAsTrapsInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			DLSendProbabilityInput.GetLineEdit().FocusEntered += () => OnSetHelpText(GGConstants.HelpText.DeathlinkSendProb);
			DLSendProbabilityInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			DLReceiveProbabilityInput.GetLineEdit().FocusEntered += () => OnSetHelpText(GGConstants.HelpText.DeathlinkReceiveProb);
			DLReceiveProbabilityInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			CruelTimeItemsInput.FocusEntered += () => OnSetHelpText(GGConstants.HelpText.CruelTimeItems);
			CruelTimeItemsInput.FocusExited += OnRemoveHelpText;

			ShuffleEnemySpritesInput.FocusEntered += () => OnSetHelpText(GGConstants.HelpText.ShuffleEnemySprites);
			ShuffleEnemySpritesInput.FocusExited += OnRemoveHelpText;

            HelpText.BbcodeEnabled = true;

			GGLogger.DebugLogToFile($"Successfully readied {nameof(ArchipelagoSettingsForm)}.");
		}
		catch(Exception error)
		{
			GGLogger.LogException($"Error occurred while readying {nameof(ArchipelagoSettingsForm)}", error);
		}
	}

	#endregion


	private void BuildPlayerSpriteOptions()
	{
		PlayerSpriteInput.AddIconItem(GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.DebugSprite), "Random", 0);
		PlayerSpriteInput.AddIconItem(GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Player_E), "Chip", 1);
		PlayerSpriteInput.AddIconItem(GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Teeth_E), "Teeth", 2);
		PlayerSpriteInput.AddIconItem(GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.BlueTank_E), "Tank", 3);
		PlayerSpriteInput.AddIconItem(GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Glider_E), "Glider", 4);
		PlayerSpriteInput.AddIconItem(GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Bug_E), "Bug", 5);
		PlayerSpriteInput.AddIconItem(GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Paramecium_E), "Paramecium", 6);
		PlayerSpriteInput.AddIconItem(GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Fireball_E), "Fireball", 7);
		PlayerSpriteInput.AddIconItem(GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Walker), "Walker", 8);
	}


	private void BuildChipLocationDisplayOptions()
	{
		ChipLocationDisplayInput.AddIconItem(GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.DebugSprite), "Random", 0);
		ChipLocationDisplayInput.AddIconItem(GameData.CustomContent.ArchipelagoSpriteFrames.GetFrameTexture("default", 1), "True", 1);
		ChipLocationDisplayInput.AddIconItem(GameData.CustomContent.ArchipelagoSpriteFrames.GetFrameTexture("default", 0), "Vague", 2);
		ChipLocationDisplayInput.AddIconItem(GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Chip), "Hidden", 3);
	}


	#region Event Handlers

	private void OnCreateSettings()
	{
		try
		{
			GGLogger.DebugLogToFile("Creating Archipelago settings...");
			OnRemoveHelpText();
			string slotName = SlotNameInput.Text;
			if(string.IsNullOrEmpty(slotName))
			{
				OnSetHelpText("[b][color=\"red\"]ERROR[/color][/b]: Slot Name is missing.");
				return;
			}
			if(slotName.Length > 16)
			{
				OnSetHelpText("[b][color=\"red\"]ERROR[/color][/b]: Slot Name is too long.");
				return;
			}

			Directory.CreateDirectory(OutputRelativePath);
			string filePath = $"{OutputRelativePath}/{slotName}.yaml";
			if (File.Exists(filePath))
			{
				DialogWindow2.ClearAllButtonEvents();
				DialogWindow2.ShowDialog($"The settings file {slotName}.yaml already exists. Do you want to overwrite it?", DialogButtonType.YesNo);
				DialogWindow2.YesButtonPressed += BuildSettingsYaml;
				DialogWindow2.NoButtonPressed += DialogWindow2.HideDialog;
				return;
			}

			BuildSettingsYaml();

			GGLogger.DebugLogToFile("Archipelago settings created successfully.");
		}
		catch(Exception error)
		{
			GGLogger.LogException("Error occurred while creating Archipelago settings", error);
		}
	}


	private void OnCancel()
	{
		Cancelled.Invoke();
	}


	private void OnSetHelpText(string content)
	{
		HelpText.Text = content;
	}


	private void OnRemoveHelpText()
	{
		OnSetHelpText(string.Empty);
	}


	private void OnGoToOutputFolder()
	{
		string outputPath = Path.GetFullPath(OutputRelativePath);
		ProcessStartInfo startInfo = new()
		{
			FileName = "explorer.exe",
			Arguments = outputPath
		};
		Process.Start(startInfo);
	}

	#endregion


	private void BuildSettingsYaml()
	{
		try
		{
			GGLogger.DebugLogToFile("Creating Archipelago settings...");

			#region Get values from form

			string slotName = SlotNameInput.Text;
			if (string.IsNullOrEmpty(slotName))
			{
				OnSetHelpText("[b][color=\"red\"]ERROR[/color][/b]: Slot Name is missing.");
				return;
			}
			if (slotName.Length > 16)
			{
				OnSetHelpText("[b][color=\"red\"]ERROR[/color][/b]: Slot Name is too long.");
				return;
			}

			string gameName = GameNameInput.Text;
			if (string.IsNullOrEmpty(gameName))
			{
				OnSetHelpText("[b][color=\"red\"]ERROR[/color][/b]: Game Name is missing.");
				return;
			}

			int scoreGoal = (int)ScoreGoalInput.Value;
			scoreGoal = Math.Max(scoreGoal, 0);

			int levelCompletionGoal = (int)LevelCompletionGoalInput.Value;
			levelCompletionGoal = Math.Max(levelCompletionGoal, 0);

			bool alphabetRandomizerEnabled = AddAlphabetItemsInput.ButtonPressed;

			bool accessibleAlphabetMenus = AccessibleMenusInput.ButtonPressed;

			string alphabetGoal = AlphabetGoalInput.Text;
			alphabetRandomizerEnabled |= (false == string.IsNullOrEmpty(alphabetGoal));

			int chipsLocationPerLevel = (int)ChipLocationsPerLevelInput.Value;
			chipsLocationPerLevel = Math.Max(Math.Min(chipsLocationPerLevel, 15), 0);

			int chipLocationDisplayIndex = ChipLocationDisplayInput.Selected;
			string chipLocationDisplay = ChipLocationDisplayInput.GetItemText(chipLocationDisplayIndex);

			int playerSpriteIndex = PlayerSpriteInput.Selected;
			string playerSprite = PlayerSpriteInput.GetItemText(playerSpriteIndex);

			int propFillerAsItems = (int)PropOfFillerAsItemsInput.Value;
			propFillerAsItems = Math.Max(Math.Min(propFillerAsItems, 100), 0);

			int propFillerAsTraps = (int)PropOfFillerAsTrapsInput.Value;
			propFillerAsTraps = Math.Max(Math.Min(propFillerAsTraps, 100), 0);

			int deathLinkSendProbability = (int)DLSendProbabilityInput.Value;
			deathLinkSendProbability = Math.Max(Math.Min(deathLinkSendProbability, 100), 0);

			int deathLinkReceiveProbability = (int)DLReceiveProbabilityInput.Value;
			deathLinkReceiveProbability = Math.Max(Math.Min(deathLinkReceiveProbability, 100), 0);

			int cruelTimeItemsIndex = CruelTimeItemsInput.Selected;
			string cruelTimeItems = CruelTimeItemsInput.GetItemText(cruelTimeItemsIndex);

			bool shuffleEnemySprites = ShuffleEnemySpritesInput.ButtonPressed;

			#endregion

			#region Write file

			string[] fileLines = [
				$"name: {slotName}",
				$"description: Game settings for {gameName}, Archipelago 0.6.7. Generated by Galaxy Gauntlet {GGConstants.GameVersion.ToRawString()}",
				$"game: {gameName}",
				$"{gameName}:",
				$"  score_goal: {scoreGoal}",
				$"  level_completion_goal: {levelCompletionGoal}",
				$"  maximum_chip_locations_per_level: {chipsLocationPerLevel}",
				$"  chip_location_display: {chipLocationDisplay.ToLower()}",
				$"  add_alphabet_items: {alphabetRandomizerEnabled}",
                $"  alphabet_goal: \"{alphabetGoal.Replace("\"", "\\\"")}\"",
				$"  accessible_alphabet_rando: {accessibleAlphabetMenus}",
                $"  player_sprite: {playerSprite.ToLower()}",
				$"  proportion_of_filler_as_useful_items: {propFillerAsItems}",
				$"  proportion_of_filler_as_traps: {propFillerAsTraps}",
				$"  death_link_send_probability: {deathLinkSendProbability}",
				$"  death_link_receive_probability: {deathLinkReceiveProbability}",
				$"  cruel_time_items: {cruelTimeItems.ToLower()}",
				$"  shuffle_enemy_sprites: {shuffleEnemySprites}",

				// TODO Regular Archipelago settings
				$"  progression_balancing: normal",
				$"  accessibility: full",
				$"  local_items: []",
				$"  non_local_items: []",
				$"  start_inventory: {{}}",
				$"  start_hints: []",
				$"  start_location_hints: []",
				$"  exclude_locations: []",
				$"  priority_locations: []"
			];
			string outputPath = Path.GetFullPath(OutputRelativePath);
			Directory.CreateDirectory(outputPath);
			string fileName = $"{outputPath}/{slotName}.yaml";
			File.WriteAllLines(fileName, fileLines);

			#endregion

			DialogWindow2.HideDialog();
			OnSetHelpText("[color=\"green\"]Archipelago settings created successfully![/color]\r\n\r\nClick on the Open Folder button to find the yaml file.");
			GGLogger.DebugLogToFile("Archipelago settings created successfully.");
		}
		catch(Exception error)
		{
			OnSetHelpText("[b][color=\"red\"]ERROR[/color][/b]: Failed to create Archipelago settings file.");
			GGLogger.LogException("Error occurred while creating Archipelago settings", error);
		}
	}
}
