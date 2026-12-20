using System.Collections.Generic;
using System.Linq;

namespace GalaxyGauntlet.scripts
{
	public static partial class GameData
	{
		public const bool LynxPedantic = false;
		public static LevelData Level = new();
    }

	/// <summary>
	/// Data pertaining to the current level and gameplay
	/// </summary>
	public class LevelData
	{
		public int MapViewportSize = 9;
        public int StandardMapViewportSize = 9;
        public int ChipsRequired = 0;
		public int ChipsCollected = 0;
		public int CurrentLevelIndex = 1;
		public int CurrentTick = 0;
		public int ChipTick = 0;
		public string Name = string.Empty;
		public string Hint = string.Empty;
		public int RestartCount = 0;
		public double Timer = 0;
		public bool TimerEnabled = false;
		public bool AcceptingPlayerInput = true;
		public bool ProcessMobs = false;
		public bool PlayerAlive = true;
		public bool IsPaused = false;
		public string DeathMessage = string.Empty;
		public int SteppingOffset = 4; // Odd or Even Step
		public Vector2I PlayerCoordinate = -Vector2I.One;
		public string[] LevelSet = [];

		// Controlled by Archipelago items
		public double ConfusionTimer = 0;
		public bool PlayerIsConfused
		{
			get
			{
				return (ConfusionTimer > 0);
			}
		}

		public bool ChipRequirementMet
		{
			get
			{
				return ChipsCollected >= ChipsRequired;
			}
		}


		public bool XRayMode
		{
			get
			{
				return PlayerHasGameItem(GGConstants.ByteCodes.Entities.SecretEye);
			}
		}


		public int TimerDisplay
		{
			get
			{
				return (int)Timer;
			}
        }

        public delegate void OnLoadCurrentLevelHandler();

        public event OnLoadCurrentLevelHandler OnLoadCurrentLevel = () => { };

		/// <summary>
		/// Queue of dispatch messages to populate whenever the player receives
		/// the Dispatch trap in Archipelago.
		/// </summary>
		public List<string> DispatchMessages = [];

		private List<MapItem2> PlayerItems = [];


        public void Reset()
		{
			GGLogger.DebugLogToFile("Resetting Level data.");
			PlayerAlive = true;
			DeathMessage = string.Empty;
			Name = string.Empty;
			Hint = string.Empty;
			ProcessMobs = false;
			TimerEnabled = false;
			Timer = 0;
			IsPaused = false;
			AcceptingPlayerInput = true;
			ConfusionTimer = 0;
			MapViewportSize = StandardMapViewportSize;
			CurrentTick = 0;
			ChipTick = 0;
			PlayerItems = [];
			DispatchMessages = [];

			ChipsRequired = 0;
			ChipsCollected = 0;
			PlayerCoordinate = -Vector2I.One;
		}


		public bool OnNextLevel()
		{
			GGLogger.DebugLogToFile("Advancing to next level...");
			RestartCount = 0;
			if(GameData.GameMode == GameMode.Campaign)
			{
				var autosave = SaveData.SaveData.GetSaveSlot(GGConstants.SaveSlotNames.Autosave);
				CurrentLevelIndex++;
				autosave.CurrentLevelIndex = CurrentLevelIndex;
				SaveData.SaveData.WriteSaveSlot(autosave);
				if(CurrentLevelIndex > autosave.LevelCount)
				{
					GGLogger.LogToAll("All levels have been beaten.");
					return true;
                }
                return false;
			}
			if(GameData.GameMode == GameMode.Archipelago)
			{
				GGLogger.DebugLogToFile("Searching for next Archipelago level.");
				int totalLevelCount = GameData.Archipelago.TotalLevelCount;
				if(totalLevelCount > 0)
				{
					var itemsReceived = GameData.Archipelago.GetItemsReceived();
					for (int i = CurrentLevelIndex + 1; i != CurrentLevelIndex; i++)
                    {
                        if (i >= totalLevelCount)
                        {
                            i = 0;
                        }

                        if (i == CurrentLevelIndex)
						{
							break;
						}

						int index = itemsReceived.FindIndex(e => e.StartsWith($"Map {i + 1} - "));
						if(index == -1)
						{
							continue;
						}

						GGLogger.DebugLogToFile($"Map {i + 1} received as item");
						string mapName = itemsReceived[index];
						if(GameData.Archipelago.HasLocationBeenChecked($"Complete {mapName}"))
                        {
							GGLogger.DebugLogToFile($"Map {i + 1} has already been completd. Skipping...");
                            continue;
						}

						GGLogger.DebugLogToFile($"Map {i + 1} selected.");
                        CurrentLevelIndex = i;
						return true;
					}
				}
				return false;
			}
			return false;
		}


		public void TogglePause()
		{
			ProcessMobs = IsPaused;
			TimerEnabled = IsPaused;
			AcceptingPlayerInput = IsPaused;
			IsPaused = !IsPaused;
		}


		public void UpdatePlayerItems(List<MapItem2> playerItems)
		{
			PlayerItems = playerItems;
		}


		public bool PlayerHasGameItem(int entityID)
		{
			return PlayerItems.Any(e => e.EntityID == entityID);
		}


		public int ItemCount(int entityID)
		{
			return PlayerItems.Count(e => e.EntityID == entityID);
		}


		public void PopulateDispatchMessages()
		{
			RandomNumberGenerator rng = new();
			int messageCount = rng.RandiRange(20, 30);
			for (int i = 0; i < messageCount; i++)
			{
				int index = rng.RandiRange(0, GGConstants.Archipelago.DispatchMessages.Length - 1);
				DispatchMessages.Add(GGConstants.Archipelago.DispatchMessages[index]);
			}
		}
	}
}
