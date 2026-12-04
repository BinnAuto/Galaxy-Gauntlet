using System.Diagnostics;

public partial class ArchipelagoSettingsForm : Node2D
{
	private const string OutputRelativePath = "./output";


	#region Child Nodes

	private UIButton CreateButton;

	private UIButton OutputButton;

	private UIButton CancelButton;

	private LineEdit SlotNameInput;

	private LineEdit GameNameInput;

	private SpinBox ScoreGoalInput;

	private SpinBox LevelCompletionGoalInput;

	private SpinBox ChipLocationsPerLevelInput;

	private OptionButton ChipLocationDisplayInput;

	private OptionButton PlayerSpriteInput;

	private SpinBox PropOfFillerAsItemsInput;

	private SpinBox PropOfFillerAsTrapsInput;

	private SpinBox DLSendProbabilityInput;

	private SpinBox DLReceiveProbabilityInput;

	private OptionButton CruelTimeItemsInput;

	private RichTextLabel HelpText;

	private DialogWindow2 DialogWindow2;

	#endregion


	#region Help Text

	private readonly string HelpText_CreateYaml = "Generates a YAML settings file from the given settings.";

	private readonly string HelpText_OutputButton = "Opens the folder containing the generated YAML files.";

	private readonly string HelpText_Cancel = "Returns to the Archipelago menu.";

    private readonly string HelpText_SlotName = string.Join("\r\n", [
		"[b][color=\"deep_sky_blue\"]Slot Name[/color][/b]",
		string.Empty,
        "Sets the player name for the Archipelago game."
	]);

	private readonly string HelpText_GameName = string.Join("\r\n", [
		"[b][color=\"deep_sky_blue\"]Game Name[/color][/b]",
		string.Empty,
        "Sets the name of the Archipelago game."
	]);

	private readonly string HelpText_ScoreGoal = string.Join("\r\n", [
		"[b][color=\"deep_sky_blue\"]Score Goal[/color][/b]",
		string.Empty,
		"Sets the minimum score needed to release the game. To disable the score goal, set this value to 0."
	]);
	private readonly string HelpText_LevelCompletionGoal = string.Join("\r\n", [
		"[b][color=\"deep_sky_blue\"]Level Completion Goal[/color][/b]",
		string.Empty,
        "Sets the number of levels to complete before the game can be released. To disable the level goal, set this value to 0."
	]);

	private readonly string HelpText_ChipLocationsPerLevel = string.Join("\r\n", [
		"[b][color=\"deep_sky_blue\"]Maximum Chip Locations per Level[/color][/b]",
		string.Empty,
		"Sets the most amount of chips in any level that can be a location in Archipelago. To disable chips from becoming locations, set this value to 0."
	]);

	private readonly string HelpText_ChipLocationDisplay = string.Join("\r\n", [
		"[b][color=\"deep_sky_blue\"]Chip Location Display[/color][/b]",
		string.Empty,
		"Sets how chip locations should appear in game. Chips that are not Archipelago locations always appear as regular chips.",
		string.Empty,
		"[b]True[/b] - The icon for uncollected locations will appear according to the item's type.",
		"[b]Vague[/b] - All uncollected locations will appear as a Helpful item.",
		"[b]Hidden[/b] - All chips display as regular chips."
	]);

	private readonly string HelpText_PlayerSprite = string.Join("\r\n", [
		"[b][color=\"deep_sky_blue\"]Player Sprite[/color][/b]",
		string.Empty,
		"Sets the sprite to use for the player character. This is a cosmetic setting and does not affect gameplay."
	]);

	private readonly string HelpText_PropFillerAsItems = string.Join("\r\n", [
		"[b][color=\"deep_sky_blue\"]Proportion of Filler as Items[/color][/b]",
		string.Empty,
		"Sets the percentage of filler items to be used for helpful items."
	]);

	private readonly string HelpText_PropFillerAsTraps = string.Join("\r\n", [
		"[b][color=\"deep_sky_blue\"]Proportion of Filler as Traps[/color][/b]",
		string.Empty,
        "After helpful items are set, this value sets the percentage of remaining filler items to be used for trap items."
	]);

	private readonly string HelpText_DeathlinkSendProb = string.Join("\r\n", [
		"[b][color=\"deep_sky_blue\"]Death Link Send Probability[/color][/b]",
		string.Empty,
		"Sets the odds out of 100 that a death will send a death link message to the Archipelago server.",
		string.Empty,
		" - To disable traditional death link, set both this value and [color=\"deep_sky_blue\"]Death Link Receive Probability[/color] to 0.",
        " - To enable traditional death link, set both this value and [color=\"deep_sky_blue\"]Death Link Receive Probability[/color] to 100."
	]);

	private readonly string HelpText_DeathlinkReceiveProb = string.Join("\r\n", [
		"[b][color=\"deep_sky_blue\"]Death Link Receive Probability[/color][/b]",
		string.Empty,
		"Sets the odds out of 100 that a death from another player will result in a death.",
		string.Empty,
		" - To disable traditional death link, set both this value and [color=\"deep_sky_blue\"]Death Link Send Probability[/color] to 0.",
        " - To enable traditional death link, set both this value and [color=\"deep_sky_blue\"]Death Link Send Probability[/color] to 100."
	]);

	private readonly string HelpText_CruelTimeItems = string.Join("\r\n", [
		"[b][color=\"deep_sky_blue\"]Enable Cruel Time Items[/color][/b]",
		string.Empty,
		"If enabled, Time Bonus and Time Penalty items will affect the timer on levels without a time limit."
	]);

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

			CreateButton = (UIButton)GetNode(nameof(CreateButton));
			CreateButton.Hovered += () => OnSetHelpText(HelpText_CreateYaml);
			CreateButton.MouseExited += OnRemoveHelpText;
			CreateButton.Pressed += OnCreateSettings;

			OutputButton = (UIButton)GetNode(nameof(OutputButton));
			OutputButton.Hovered += () => OnSetHelpText(HelpText_OutputButton);
			OutputButton.MouseExited += OnRemoveHelpText;
			OutputButton.Pressed += OnGoToOutputFolder;

			CancelButton = (UIButton)GetNode(nameof(CancelButton));
            CancelButton.Hovered += () => OnSetHelpText(HelpText_Cancel);
            CancelButton.MouseExited += OnRemoveHelpText;
            CancelButton.Pressed += OnCancel;

			var formContainer = (VBoxContainer)GetNode("Form/ScrollContainer/FormContainer");

			SlotNameInput = (LineEdit)formContainer.GetNode("Names/SlotName/Input");
			SlotNameInput.FocusEntered += () => OnSetHelpText(HelpText_SlotName);
			SlotNameInput.FocusExited += OnRemoveHelpText;

			GameNameInput = (LineEdit)formContainer.GetNode("Names/GameName/Input");
			GameNameInput.FocusEntered += () => OnSetHelpText(HelpText_GameName);
            GameNameInput.FocusExited += OnRemoveHelpText;

			ScoreGoalInput = (SpinBox)formContainer.GetNode("Goals/ScoreGoal/Input");
            ScoreGoalInput.GetLineEdit().FocusEntered += () => OnSetHelpText(HelpText_ScoreGoal);
			ScoreGoalInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			LevelCompletionGoalInput = (SpinBox)formContainer.GetNode("Goals/LevelCompletionGoal/Input");
			LevelCompletionGoalInput.GetLineEdit().FocusEntered += () => OnSetHelpText(HelpText_LevelCompletionGoal);
			LevelCompletionGoalInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			ChipLocationsPerLevelInput = (SpinBox)formContainer.GetNode(nameof(ChipLocationsPerLevelInput));
			ChipLocationsPerLevelInput.GetLineEdit().FocusEntered += () => OnSetHelpText(HelpText_ChipLocationsPerLevel);
			ChipLocationsPerLevelInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			ChipLocationDisplayInput = (OptionButton)formContainer.GetNode("DisplaySettings/ChipLocationDisplay/Input");
			ChipLocationDisplayInput.FocusEntered += () => OnSetHelpText(HelpText_ChipLocationDisplay);
			ChipLocationDisplayInput.FocusExited += OnRemoveHelpText;

			PlayerSpriteInput = (OptionButton)formContainer.GetNode("DisplaySettings/PlayerSprite/Input");
			PlayerSpriteInput.FocusEntered += () => OnSetHelpText(HelpText_PlayerSprite);
			PlayerSpriteInput.FocusExited += OnRemoveHelpText;

			PropOfFillerAsItemsInput = (SpinBox)formContainer.GetNode("FillerModifiers/AsItems/Input");
			PropOfFillerAsItemsInput.GetLineEdit().FocusEntered += () => OnSetHelpText(HelpText_PropFillerAsItems);
			PropOfFillerAsItemsInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			PropOfFillerAsTrapsInput = (SpinBox)formContainer.GetNode("FillerModifiers/AsTraps/Input");
			PropOfFillerAsTrapsInput.GetLineEdit().FocusEntered += () => OnSetHelpText(HelpText_PropFillerAsTraps);
			PropOfFillerAsTrapsInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			DLSendProbabilityInput = (SpinBox)formContainer.GetNode("DeathLink/SendProbability/Input");
			DLSendProbabilityInput.GetLineEdit().FocusEntered += () => OnSetHelpText(HelpText_DeathlinkSendProb);
			DLSendProbabilityInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			DLReceiveProbabilityInput = (SpinBox)formContainer.GetNode("DeathLink/ReceiveProbability/Input");
			DLReceiveProbabilityInput.GetLineEdit().FocusEntered += () => OnSetHelpText(HelpText_DeathlinkReceiveProb);
			DLReceiveProbabilityInput.GetLineEdit().FocusExited += OnRemoveHelpText;

			CruelTimeItemsInput = (OptionButton)formContainer.GetNode(nameof(CruelTimeItemsInput));
			CruelTimeItemsInput.FocusEntered += () => OnSetHelpText(HelpText_CruelTimeItems);
			CruelTimeItemsInput.FocusExited += OnRemoveHelpText;

			HelpText = (RichTextLabel)GetNode(nameof(HelpText));
			HelpText.BbcodeEnabled = true;

			DialogWindow2 = (DialogWindow2)GetNode(nameof(DialogWindow2));

			GGLogger.DebugLogToFile($"Successfully readied {nameof(ArchipelagoSettingsForm)}.");
		}
		catch(Exception error)
		{
			GGLogger.LogException($"Error occurred while readying {nameof(ArchipelagoSettingsForm)}", error);
		}
	}

	#endregion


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

			int chipsLocationPerLevel = (int)ChipLocationsPerLevelInput.Value;
			chipsLocationPerLevel = Math.Max(Math.Min(chipsLocationPerLevel, 15), 0);

			int chipLocationDisplayIndex = ChipLocationDisplayInput.Selected;
			string chipLocationDisplay = ChipLocationDisplayInput.GetItemText(chipLocationDisplayIndex);

			int playerSpriteIndex = PlayerSpriteInput.Selected;
			string playerSprite = PlayerSpriteInput.GetItemText(playerSpriteIndex);

			int propFillerAsItems = (int)PropOfFillerAsItemsInput.Value;
			propFillerAsItems = Math.Max(Math.Min(chipsLocationPerLevel, 100), 0);

			int propFillerAsTraps = (int)PropOfFillerAsTrapsInput.Value;
			propFillerAsTraps = Math.Max(Math.Min(propFillerAsTraps, 100), 0);

			int deathLinkSendProbability = (int)DLSendProbabilityInput.Value;
			deathLinkSendProbability = Math.Max(Math.Min(deathLinkSendProbability, 100), 0);

			int deathLinkReceiveProbability = (int)DLReceiveProbabilityInput.Value;
			deathLinkReceiveProbability = Math.Max(Math.Min(deathLinkReceiveProbability, 100), 0);

			int cruelTimeItemsIndex = CruelTimeItemsInput.Selected;
			string cruelTimeItems = CruelTimeItemsInput.GetItemText(cruelTimeItemsIndex);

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
				$"  player_sprite: {playerSprite.ToLower()}",
				$"  proportion_of_filler_as_useful_items: {propFillerAsItems}",
				$"  proportion_of_filler_as_traps: {propFillerAsTraps}",
				$"  death_link_send_probability: {deathLinkSendProbability}",
				$"  death_link_receive_probability: {deathLinkReceiveProbability}",
				$"  cruel_time_items: {cruelTimeItems.ToLower()}",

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
