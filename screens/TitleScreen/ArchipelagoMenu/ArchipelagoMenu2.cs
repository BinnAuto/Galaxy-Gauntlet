using GalaxyGauntlet.scripts;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

public partial class ArchipelagoMenu2 : Node2D
{
	private DialogWindow2 DialogWindow2;

	private ArchipelagoConnectForm ArchipelagoConnectForm;

	private ArchipelagoSettingsForm ArchipelagoSettingsForm;

	private UIButton BuildSettingsButton;

	private UIButton ConnectButton;

	private UIButton BackButton;


	#region Delegates and Events

	public delegate void OnMenuChangeHandler(int menuIndex);

	public event OnMenuChangeHandler OnMenuChange = menuIndex => { };

	#endregion


	#region Godot Overrides

	public override void _Ready()
	{
		try
		{
			GGLogger.DebugLogToFile($"Readying {nameof(ArchipelagoMenu2)} prefab...");

			DialogWindow2 = (DialogWindow2)GetNode(nameof(DialogWindow2));

			ArchipelagoConnectForm = (ArchipelagoConnectForm)GetNode(nameof(ArchipelagoConnectForm));
			ArchipelagoConnectForm.Visible = false;
			ArchipelagoConnectForm.Connected += OnArchipelagoConnected;
			ArchipelagoConnectForm.Cancelled += OnArchipelagoCancel;

			ArchipelagoSettingsForm = (ArchipelagoSettingsForm)GetNode(nameof(ArchipelagoSettingsForm));
			ArchipelagoSettingsForm.Visible = false;
			ArchipelagoSettingsForm.Cancelled += OnCloseArchipelagoSettings;

			BuildSettingsButton = (UIButton)GetNode(nameof(BuildSettingsButton));
			BuildSettingsButton.Pressed += OnBuildSettings;

			ConnectButton = (UIButton)GetNode(nameof(ConnectButton));
			ConnectButton.Pressed += OnConnect;

			BackButton = (UIButton)GetNode(nameof(BackButton));
			BackButton.Pressed += OnBack;

			GGLogger.DebugLogToFile($"Successfully readied {nameof(ArchipelagoMenu2)} prefab.");
		}
		catch (Exception error)
		{
			GGLogger.LogException($"Error occurred while readying {nameof(ArchipelagoMenu2)}", error);
		}
	}

	#endregion


	#region Event Handlers

	private void OnBuildSettings()
	{
		ArchipelagoSettingsForm.Visible = true;
		ArchipelagoConnectForm.Visible = false;
	}


	private void OnConnect()
	{
		ArchipelagoSettingsForm.Visible = false;
		ArchipelagoConnectForm.Visible = true;
	}


	private void OnArchipelagoConnected()
	{
		GameData.GameMode = GameMode.Archipelago;
		string apLevelHash = GameData.Archipelago.GetSlotDataKeyOrDefault(GGConstants.Archipelago.SlotDataKeys.LevelHash, string.Empty);
		GGLogger.DebugLogToFile($"Level hash from AP World: {apLevelHash}");
		if(string.IsNullOrEmpty(apLevelHash))
		{
			DialogWindow2.ClearAllButtonEvents();
			GameData.Archipelago.DisableAlphabetRando = true;
            DialogWindow2.ShowDialog("The current level set cannot be determined to match the given AP world.\nWARNING: This could cause incorrect items to be sent to the server.\nDo you want to continue?", DialogButtonType.YesNo);
            GameData.Archipelago.DisableAlphabetRando = false;
            DialogWindow2.YesButtonPressed += ToLevelSelect;
			DialogWindow2.NoButtonPressed += async () =>
			{
				await GameData.Archipelago.DisconnectFromServer();
				DialogWindow2.HideDialog();
			};
			return;
		}

		string localLevelHash = GetLevelSetHash();
		GGLogger.DebugLogToFile($"Local level hash: {localLevelHash}");
		if(localLevelHash == apLevelHash)
		{
			ToLevelSelect();
			return;
		}

		DialogWindow2.ClearAllButtonEvents();
        GameData.Archipelago.DisableAlphabetRando = true;
        DialogWindow2.ShowDialog("The current level set does not seem to match the set used to generate this AP world.\nWARNING: This could cause incorrect items to be sent to the server.\nDo you want to continue?", DialogButtonType.YesNo);
        GameData.Archipelago.DisableAlphabetRando = false;
		DialogWindow2.YesButtonPressed += ToLevelSelect;
		DialogWindow2.NoButtonPressed += async () =>
		{
			await GameData.Archipelago.DisconnectFromServer();
			DialogWindow2.HideDialog();
		};
	}


	private void OnArchipelagoCancel()
	{
		ArchipelagoConnectForm.Visible = false;
	}


	private void OnCloseArchipelagoSettings()
	{
		ArchipelagoSettingsForm.Visible = false;
	}



	private void OnBack()
	{
		OnMenuChange.Invoke(GGConstants.MenuIndexes.TitleOrPauseMenu);
	}

	#endregion

	private void ToLevelSelect()
	{
		GameData.GameMode = GameMode.Archipelago;
		GGLogger.DebugLogToFile("Loading level select screen.");
		GetTree().ChangeSceneToFile(GGConstants.ScenePaths.LevelSelect);
	}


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
}
