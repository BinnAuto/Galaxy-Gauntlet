using System.Linq;

namespace GalaxyGauntlet.scripts
{	
	/*
	 * Contains communication methods between different properties of GameData
	 */
    public static partial class GameData
	{
        public static GameMode GameMode = GameMode.Campaign;
        
		public static void Initialize(Vector2I windowSize)
		{
			GGLogger.DebugLogToFile($"Initializing {nameof(GameData)}...");
			InitialWindowResolution = windowSize;
			Archipelago = new();
			Archipelago.OnDeathMessage += OnSetDeathMessage;
			Archipelago.OnItemReceived += OnArchipelagoItemReceived;
			Map = new();
			Level = new();
			LoadSettings();
			GGLogger.LogToAll("Successfully initialized GameData.");
		}


		#region Settings

		// Audio Settings
		public static double MasterVolume = 50;

		public static double MusicVolume = 50;

		public static double SFXVolume = 50;

		public static double WindowMagnifier = 1; 
		
		private const string GameConfigFilePath = "user://gamedata.config";

		private const string GameDataConfigSection = "GameData";

		private static ConfigFile ConfigFile = new();

		public static Vector2I? InitialWindowResolution;


		public static void LoadSettings()
		{
			GGLogger.DebugLogToFile("Loading global settings...");
			var loadResult = ConfigFile.Load(GameConfigFilePath);
			if (loadResult == Error.Ok)
			{
				Archipelago.GameName = (string)ConfigFile.GetValue(GameDataConfigSection, GGConstants.Settings.ArchipelagoGameName, "Chip's Challenge");
				Archipelago.Server = (string)ConfigFile.GetValue(GameDataConfigSection, GGConstants.Settings.ArchipelagoServer, "archipelago.gg");
				Archipelago.Port = (int)ConfigFile.GetValue(GameDataConfigSection, GGConstants.Settings.ArchipelagoPort, string.Empty);
				Archipelago.SlotName = (string)ConfigFile.GetValue(GameDataConfigSection, GGConstants.Settings.ArchipelagoSlotName, string.Empty);
				Archipelago.Password = (string)ConfigFile.GetValue(GameDataConfigSection, GGConstants.Settings.ArchipelagoPassword, string.Empty);
				MasterVolume = (double)ConfigFile.GetValue(GameDataConfigSection, GGConstants.Settings.MasterVolume, 50);
				MusicVolume = (double)ConfigFile.GetValue(GameDataConfigSection, GGConstants.Settings.MusicVolume, 50);
				SFXVolume = (double)ConfigFile.GetValue(GameDataConfigSection, GGConstants.Settings.SoundEffectsVolume, 50);
				WindowMagnifier = (int)ConfigFile.GetValue(GameDataConfigSection, GGConstants.Settings.WindowMagnifier, 1);
			}
			SaveSettings();
			GGLogger.DebugLogToFile("Successfully loaded global settings.");
		}


		public static void SaveSettings()
		{
			try
			{
				GGLogger.DebugLogToFile("Saving global settings...");
				GGLogger.DebugLogToFile($"Archipelago Game Name: {Archipelago.GameName}");
				GGLogger.DebugLogToFile($"Archipelago Server Name: {Archipelago.Server}");
				GGLogger.DebugLogToFile($"Archipelago Port: {Archipelago.Port}");
				GGLogger.DebugLogToFile($"Archipelago Slot Name: {Archipelago.SlotName}");
				GGLogger.DebugLogToFile($"Archipelago Password: { new string('*', Archipelago.Password?.Length ?? 0)}");
				GGLogger.DebugLogToFile($"Master Volume: {MasterVolume}");
				GGLogger.DebugLogToFile($"Music Volume: {MusicVolume}");
				GGLogger.DebugLogToFile($"Window Magnifier: {WindowMagnifier}");

				ConfigFile.SetValue(GameDataConfigSection, GGConstants.Settings.ArchipelagoGameName, Archipelago.GameName);
				ConfigFile.SetValue(GameDataConfigSection, GGConstants.Settings.ArchipelagoServer, Archipelago.Server);
				ConfigFile.SetValue(GameDataConfigSection, GGConstants.Settings.ArchipelagoPort, Archipelago.Port.ToString());
				ConfigFile.SetValue(GameDataConfigSection, GGConstants.Settings.ArchipelagoSlotName, Archipelago.SlotName);
				ConfigFile.SetValue(GameDataConfigSection, GGConstants.Settings.ArchipelagoPassword, Archipelago.Password);
				ConfigFile.SetValue(GameDataConfigSection, GGConstants.Settings.MasterVolume, MasterVolume);
				ConfigFile.SetValue(GameDataConfigSection, GGConstants.Settings.MusicVolume, MusicVolume);
				ConfigFile.SetValue(GameDataConfigSection, GGConstants.Settings.SoundEffectsVolume, SFXVolume);
				ConfigFile.SetValue(GameDataConfigSection, GGConstants.Settings.WindowMagnifier, WindowMagnifier);
				ConfigFile.Save(GameConfigFilePath);

				Common.Global.SetBusVolume(GGConstants.AudioBuses.Master, MasterVolume);
				Common.Global.SetBusVolume(GGConstants.AudioBuses.Music, MusicVolume);
				GGLogger.DebugLogToFile("Successfully saved global settings.");
			}
			catch(Exception error)
			{
				GGLogger.LogException("Error occurred while saving global settings", error);
			}
		}

        #endregion


		#region Button Press Methods

		// TurnTanks
		public static void BlueButtonPressed(Vector2I sourceCoordinate)
		{
			for (int x = 0; x < Map.Dimensions.X; x++)
			{
				for (int y = 0; y < Map.Dimensions.Y; y++)
				{
					var currentTile = Map.GetTile2(new(x, y));
					if (Map.Creatures2[x, y] is BlueTankCreature2 tank)
					{
                        if (currentTile is CloneMachineTile2 || currentTile is IceTile2)
                        {
                            continue;
                        }
                        tank.AboutFace();
					}
					if (Map.LynxCreatures2[x, y] is LynxBlueTankCreature2 lynxTank)
					{
                        if (currentTile is CloneMachineTile2 || currentTile is IceTile2)
                        {
                            continue;
                        }
						lynxTank.SetCreatureState(CreatureStateFlags.Reverse);
					}
				}
			}
		}


		// ToggleWalls
		public static void GreenButtonPressed(Vector2I sourceCoordinate)
		{
			for(int x = 0; x < Map.Dimensions.X; x++)
			{
				for(int y = 0; y < Map.Dimensions.Y; y++)
				{
					if (Map.Tiles2[x, y] is GreenToggleTile2 toggle)
					{
						toggle.Toggle();
					}
				}
			}
		}


		// ActivateCloner
		public static void RedButtonPressed(Vector2I sourceCoordinate)
		{
			int x = sourceCoordinate.X;
			int y = sourceCoordinate.Y;
			while(true)
			{
				Vector2I mapCoordinate = new(x, y);
				var mapTile = Map.GetTile2(mapCoordinate);
				if(mapTile is CloneMachineTile2)
				{
					Map.CloneCreature(mapCoordinate);
					return;
				}

				// Move to next coordinate
				x++;
				if (x >= Map.Dimensions.X)
				{
					x = 0;
					y++;
				}
				if (y >= Map.Dimensions.Y)
				{
					x = 0;
					y = 0;
				}
				if(sourceCoordinate == new Vector2I(x, y))
				{
                    Common.GGLogger.LogToFile("Fiddlesticks! This level has red buttons but no cloning machines!");
					return;
				}
			}
		}


		// SpringTrap
		public static void BrownButtonPressed(Vector2I sourceCoordinate)
        {
            int x = sourceCoordinate.X;
            int y = sourceCoordinate.Y;
			while(true)
			{
				Vector2I mapCoordinate = new(x, y);
				var mapTile = Map.GetTile2(mapCoordinate);
				if(mapTile is TrapTile2 trapTile)
				{
					trapTile.OpenTrap();
					return;
                }

                // Move to next coordinate
                x++;
                if (x >= Map.Dimensions.X)
                {
                    x = 0;
                    y++;
                }
                if (y >= Map.Dimensions.Y)
                {
                    x = 0;
                    y = 0;
                }
                if (sourceCoordinate == new Vector2I(x, y))
                {
                    Common.GGLogger.LogToFile("Rats! This level has brown buttons but no traps!");
                    return;
                }
            }
        }


		public static void SpringTrap(Vector2I sourceCoordinate)
		{
			int x = sourceCoordinate.X;
			int y = sourceCoordinate.Y;
			while(true)
            {
                Vector2I mapCoordinate = new(x, y);
                var mapTile = Map.GetTile2(mapCoordinate);
                if (mapTile is TrapTile2 trapTile)
                {
					bool trapWasActive = trapTile.IsActive;
					trapTile.OpenTrap();
					var trappedCreature = Map.GetLynxCreature(mapCoordinate);
					trappedCreature?.AdvanceCreature(trapWasActive);
                    return;
                }

                // Move to next coordinate
                x++;
                if (x >= Map.Dimensions.X)
                {
                    x = 0;
                    y++;
                }
                if (y >= Map.Dimensions.Y)
                {
                    x = 0;
                    y = 0;
                }
                if (sourceCoordinate == new Vector2I(x, y))
                {
                    Common.GGLogger.LogToFile("Rats! This level has brown buttons but no traps!");
                    return;
                }
            }
		}

		#endregion


		#region Global Methods

		public static void LoadCurrentLevel()
		{
			GGLogger.DebugLogToFile("Loading current level...");
			Map.Reset();
			Level.Reset();
			string mapPath = Level.LevelSet[Level.CurrentLevelIndex];
			LevelLoader.LoadLevel(mapPath);
			Map.Rerender = true;
            Level.Timer = Map.TimeLimit + 0.999999;
        }


		public static void OnLevelComplete()
		{
			GGLogger.LogToAll("Level completed.");
			Level.ProcessMobs = false;
			Level.AcceptingPlayerInput = false;
			Level.TimerEnabled = false;
			if (GameMode == GameMode.Archipelago)
			{
				string location = $"Complete Map {Level.CurrentLevelIndex + 1} - {Level.Name}";
				long locationId = Archipelago.GetLocationIdByName(location);
				if(locationId == -1)
				{
					return;
				}

				if(false == Archipelago.IsLocationChecked(locationId))
				{
					Archipelago.NumLevelsCompleted++;
					Archipelago.SendLocationCheck(location);
				}
				if (Level.RestartCount == 0)
				{
					location += " (No Resets)";
					Archipelago.SendLocationCheck(location);
				}
			}
		}


		public static void OnChipCollected(ChipItem2 chip)
		{
			GGLogger.DebugLogToFile($"Chip collected at {chip.Coordinate}.");
			Level.ChipsCollected++;
			if (GameMode is GameMode.Archipelago)
			{
				string locationName = chip.GetArchipelagoLocationName();
				Archipelago.SendLocationCheck(locationName);
			}
			Map.RemoveItem2(chip.Coordinate);
		}


		public static void OnPlayerDeath()
		{
			Level.ProcessMobs = false;
			Level.AcceptingPlayerInput = false;
			Level.TimerEnabled = false;
			Level.PlayerAlive = false;
			Archipelago.SendDeathLinkMessage();
		}


		public static bool PlayerHasPendingItem(int entityID)
		{
			return Archipelago.PendingItems.Any(e => e.EntityID == entityID);
		}


		public static int PendingItemCount(int entityID)
		{
			return Archipelago.PendingItems.Count(e => e.EntityID == entityID);
        }


        private static void OnSetDeathMessage(string message)
        {
            Level.DeathMessage = message;
        }


        private static void OnArchipelagoItemReceived(string itemName)
		{
			switch (itemName)
			{
				case GGConstants.Archipelago.TrapNames.Confusion:
					RandomNumberGenerator rng = new();
					Level.ConfusionTimer = rng.RandiRange(20, 40);
					break;

				case GGConstants.Archipelago.TrapNames.Dispatch:
					Level.PopulateDispatchMessages();
					break;

				case GGConstants.Archipelago.ItemNames.TimeBonus:
					if(Map.TimeLimit == 0)
					{
						if(false == Archipelago.EnableCruelTimeItems)
						{
							break;
						}
						// Turns untimed levels into timed levels (hurry up!!!)
					}

					Map.TimeLimit = 10;
					Level.Timer += 10;
					break;

				case GGConstants.Archipelago.TrapNames.TimePenalty:
					if(Map.TimeLimit == 0)
					{
						if(false == Archipelago.EnableCruelTimeItems)
						{
							break;
						}

						// Instant death on untimed levels
						Level.DeathMessage = GGConstants.DeathMessages.OutOfTime;
						break;
					}

					Level.Timer -= 10;
					break;

				case GGConstants.Archipelago.TrapNames.Walker:
					Map.AddCreatureAtRandom(new LynxWalkerCreature2(Vector2I.Zero));
					break;

				case GGConstants.Archipelago.TrapNames.Blob:
					Map.AddCreatureAtRandom(new LynxBlobCreature2(Vector2I.Zero));
					break;

				case GGConstants.Archipelago.TrapNames.Teeth:
					Map.AddCreatureAtRandom(new LynxTeethCreature2(Vector2I.Zero));
					break;

				case GGConstants.Archipelago.ItemNames.BigMap:
					Level.MapViewportSize = Mathf.Min(15, Level.MapViewportSize + 6);
					break;

				case GGConstants.Archipelago.TrapNames.SmallMap:
					Level.MapViewportSize = Mathf.Max(5, Level.MapViewportSize - 4);
					break;

				default:
					// Item is either a progression item or has already
					// been processed in the Archipelago subclass.
					break;
			}
		}

		public static Vector2I GetPlayerInput()
		{
			Vector2I input = Vector2I.Zero;
			if (Input.IsActionPressed("player_up"))
			{
				input = new(0, -1);
			}
			if (Input.IsActionPressed("player_down"))
			{
				input = new(0, 1);
			}
			if (Input.IsActionPressed("player_left"))
			{
				input = new(-1, 0);
			}
			if (Input.IsActionPressed("player_right"))
			{
				input = new(1, 0);
			}
			if(Level.PlayerIsConfused)
			{
				input *= -1;
			}
			return input;
		}

		#endregion
	}
}
