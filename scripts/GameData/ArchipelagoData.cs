using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.Models;
using GalaxyGauntlet.scripts.SaveData;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.WebSockets;
using System.Text.Json;
using System.Threading.Tasks;
using DeathLinkData = Archipelago.MultiClient.Net.BounceFeatures.DeathLink.DeathLink;

namespace GalaxyGauntlet.scripts
{
	public static partial class GameData
	{
		public static ArchipelagoData Archipelago = new();
	}

	public class ArchipelagoData
	{
		/*
		 * Indicates if a given game item unlock has been received. For non-Archipelago 
		 * gamemodes, these are always set to true
		 */
		#region Item Unlock Flags

		public bool RedKeyUnlocked = true;
		public bool BlueKeyUnlocked = true;
		public bool YellowKeyUnlocked = true;
		public bool GreenKeyUnlocked = true;
		public bool IceSkatesUnlocked = true;
		public bool FireBootsUnlocked = true;
		public bool SuctionBootsUnlocked = true;
		public bool FlippersUnlocked = true;
		public bool HelmetUnlocked = true;
		public bool SecretEyeUnlocked = true;

		#endregion


		/*
		 * Contains information about the current connection to the Archipelago server.
		 */
		#region Archipelago Connection

		private ArchipelagoSession Session = null;

		public string GameName { get; set; } = string.Empty;

		public string Server { get; set; } = string.Empty;

		public int? Port { get; set; } = null;

		public string SlotName { get; set; } = string.Empty;

		public string Password { get; set; } = string.Empty;

		public int? SlotId { get; set; } = null;

		#endregion


		/*
		 * Contains gameplay-relevant Archipelago data such as settings, items, and 
		 * locations.
		 */
		#region Archipelago Data

		/// <summary>
		/// The odds that a player death will send a death link message to the server. Represented as
		/// odds out of 100.
		/// </summary>
		public long DeathLinkSendProbability = 0;

		/// <summary>
		/// The odds that an incoming death link message is processed. Represented as odds out of 100.
		/// </summary>
		public long DeathLinkReceiveProbability = 0;

		/// <summary>
		/// Is the game currently processing an incoming death link command? Prevents death link loops.
		/// </summary>
		public bool IsProcessingDeathLink = false;

		/// <summary>
		/// Should Time Penalty and Time Bonus items take effect on untimed levels?
		/// </summary>
		public bool EnableCruelTimeItems = false;

		public bool AddAlphabetItems = false;

		/// <summary>
		/// Temporary flag used to show important text in full.
		/// </summary>
		public bool DisableAlphabetRando = false;

		/// <summary>
		/// Are menu objects exempt from the Alphabet Rando effect?
		/// </summary>
		public bool AccessibleAlphabetRando = false;

		/// <summary>
		/// Determines how a chip should display ingame if it is an Archipelago location.
		/// </summary>
		public long ChipLocationDisplay = 0;

		/// <summary>
		/// Stores the number of levels that the player has completed. This can be used
		/// toward checking if the win condition has been met.
		/// </summary>
		public int NumLevelsCompleted = 0;

		public long PlayerSpriteIndex = GGConstants.Archipelago.PlayerSpriteIndexes.Chip;

		/// <summary>
		/// A list of level file names to ignore when displaying the level select list.
		/// This list is defined in the APWorld file and stored in game's slot data.
		/// </summary>
		public string[] LevelFilesToIgnore = [];

		/// <summary>
		/// The list of single-use items the player has received. The player receives
		/// these items when they are in a level.
		/// </summary>
		public List<MapItem2> PendingItems = [];

		private bool InitialProcessingComplete = false;
		private DeathLinkService DeathLinkService = null;
		private List<string> ItemsReceived = [];
		private List<long> LocationsChecked = [];
		private Dictionary<int, int> EnemySpriteMapping = [];
		private Dictionary<string, object> SlotData = [];
		private Dictionary<long, ScoutedItemInfo> ScoutedItems = [];


		public bool IsReleased
		{
			get
			{
				return Session.Locations.AllLocations.Count == Session.Locations.AllLocationsChecked.Count;
			}
		}

		/// <summary>
		/// Returns the total score required to meet the goal condition. A goal of 0 means this
		/// goal is disabled.
		/// </summary>
		public long ScoreGoal
		{
			get
			{
				return GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.ScoreGoal, 0);
			}
		}


		/// <summary>
		/// Returns the number of completed levels required to meet the goal condition.
		/// A goal of 0 means this goal is disabled.
		/// </summary>
		public long LevelCompletionGoal
		{
			get
			{
				long result = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.LevelCompletionGoal, 0);
				if(result == 0 && ScoreGoal == 0 && string.IsNullOrEmpty(AlphabetGoal))
				{
					result = TotalLevelCount;
				}
				return result;
			}
		}


		public string AlphabetGoal
		{
			get
			{
				string result = GetSlotDataKeyOrDefault(GGConstants.Archipelago.SlotDataKeys.AlphabetGoal, string.Empty);
				return result;
			}
		}


		public int TotalLevelCount

        {
			get
			{
                return (int)GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.TotalLevelCount, 0);
            }
		}


		/// <summary>
		/// Returns the player's current total score.
		/// </summary>
		public long CurrentTotalScore
		{
			get
			{
				if (NumLevelsCompleted == 0)
				{
					return 0;
				}


				var archipelagoData = SaveData.SaveData.GetSaveSlot(GGConstants.SaveSlotNames.Archipelago);
				return archipelagoData.HighScores.Sum(e => e.Value);
			}
		}

        #endregion


		/*
		 * Contains event handlers to allow Archiepago events to communicate with
		 * other areas in GameData
		 */
        #region External Event Emitters

        public delegate void OnItemReceivedHandler(string itemName);

        public event OnItemReceivedHandler OnItemReceived = (itemName) => { };

        public delegate void OnDeathMessageHandler(string message);

        public event OnDeathMessageHandler OnDeathMessage = (message) => { };

        #endregion


        /// <summary>
        /// Resets the object's data state.
        /// </summary>
        private void Reset()
		{
			GGLogger.DebugLogToFile("Resetting Archipelago data.");
			Session = null;
			GameName = string.Empty;
			Server = string.Empty;
			Port = null;
			SlotName = string.Empty;
			Password = string.Empty;

            DeathLinkService = null;
			LocationsChecked = [];
			EnableCruelTimeItems = false;
			LevelFilesToIgnore = [];
			PlayerSpriteIndex = GGConstants.Archipelago.PlayerSpriteIndexes.Chip;

			NumLevelsCompleted = 0;
			SlotId = null;
			SlotData = [];
			PendingItems = [];
			SaveData.SaveData.DeleteSaveSlot(GGConstants.SaveSlotNames.Archipelago);
			SaveData.SaveData.WriteSaveSlot(new(GGConstants.SaveSlotNames.Archipelago));
		}


		#region Server Connect Methods

		/// <summary>
		/// Attempts to connect to the Archipelago server using the given parameters
		/// </summary>
		public async Task ConnectToServer(string gameName, string server, int port, string slotName, string password)
		{
			try
			{
				GGLogger.DebugLogToFile("Connecting to Archipelago server...");
				Reset();
				BuildSession(server, port);
				ConnectToServer(gameName, slotName, password);

				GameName = gameName;
				Server = server;
				Port = port;
				SlotName = slotName;
				Password = password;
				GameData.SaveSettings();

				// Load from Slot Data
				await LoadGameSaveFromSlotData();
				LoadArchipelagoGameSettings();
				InitialProcessingComplete = true;
                await ScoutAPLocations();
                GGLogger.LogToFile("Successfully connected to Archipelago server");
			}
			catch (Exception e)
			{
                GGLogger.LogException("Error occurred while connecting to Archipelago server", e);
				Session = null;
				throw;
			}
		}


		/// <summary>
		/// Disconnects from the Archipelago server.
		/// </summary>
		public async Task DisconnectFromServer()
		{
			try
			{
				if(Session == null)
				{
					return;
				}

				GGLogger.DebugLogToFile("Disconnecting from Archipelago server...");
				await Session.Socket.DisconnectAsync();
				Reset();
				GGLogger.LogToFile("Successfully disconnected from Archipelago server.");
			}
			catch (Exception e)
			{
                GGLogger.LogException("Error occurred while disconnecting from Archipelago server", e);
			}
		}


		#region Socket Events

		private void OnSocketOpened()
		{
            GGLogger.LogToFile("Socket opened");
		}


		private void OnSocketClosed(string reason)
		{
            GGLogger.LogToFile($"Socket closed with reason {reason}");
			GameData.Level.DeathMessage = GGConstants.DeathMessages.ArchipelagoDisconnect;
		}


		private void OnSocketError(Exception error, string message)
		{
			string type = error.GetType().FullName;
			if(error is WebSocketException webSocketException)
			{
				if(webSocketException.WebSocketErrorCode == WebSocketError.ConnectionClosedPrematurely)
                {
                    GameData.Level.DeathMessage = GGConstants.DeathMessages.ArchipelagoDisconnect;
                }
			}
            GGLogger.LogException($"Socket error occurred: {message}", error);
		}

		#endregion


		#region Connection Helper Methods

		private void BuildSession(string server, int port)
		{
			GGLogger.DebugLogToFile($"Creating Archipelago session to {server}:{port}...");
			Session = ArchipelagoSessionFactory.CreateSession(server, port);
			Session.Socket.SocketOpened += OnSocketOpened;
			Session.Socket.SocketClosed += OnSocketClosed;
			Session.Socket.ErrorReceived += OnSocketError;
			Session.Locations.CheckedLocationsUpdated += OnLocationChecked;
			Session.Items.ItemReceived += OnItemAddedToQueue;
			GGLogger.LogToFile("Successfully created Archipelago session.");
		}


		private void ConnectToServer(string gameName, string slotName, string password)
		{
			GGLogger.DebugLogToFile("Connecting to Archipelago server...");
			GGLogger.DebugLogToFile($"Game name: {gameName}");
			GGLogger.DebugLogToFile($"Slot name: {slotName}");
			GGLogger.DebugLogToFile($"Password: {new string('*', password?.Length ?? 0)}");
			var loginResult = Session.TryConnectAndLogin(gameName, slotName, ItemsHandlingFlags.AllItems, password: password, tags: ["AP"]);
			if (false == loginResult.Successful)
			{
				var loginFailure = (LoginFailure)loginResult;
				string exceptionMessage = $"The following errors occurred while attempting to connect:";
				if (loginFailure.Errors.Length > 0)
				{
					exceptionMessage += $"\r\n{loginFailure.Errors.Join("\r\n")}";
                    GGLogger.LogException("Error occurred while connecting to Archipelago server", new(exceptionMessage));

					throw new(loginFailure.Errors[0]);
				}

				throw new("Unexpected error occurred while connecting to Archipelago server.");
			}

			SlotData = ((LoginSuccessful)loginResult).SlotData;
			GGLogger.LogToFile("Successfully connected to Archipelago server.");
		}


		private async Task LoadGameSaveFromSlotData()
		{
			GGLogger.DebugLogToFile("Loading Archipelago save from server slot data...");
			SaveSlot apSaveSlot = new(GGConstants.SaveSlotNames.Archipelago);
			var saveData = Session.DataStorage[GGConstants.Archipelago.DataStorageKeys.SaveData];
			string saveDataJson = $"{await saveData.GetAsync()}";
			if (false == string.IsNullOrEmpty(saveDataJson))
			{
				apSaveSlot = JsonSerializer.Deserialize<SaveSlot>(saveDataJson);
			}
			SaveData.SaveData.WriteSaveSlot(apSaveSlot);

			GGLogger.LogToFile("Successfully loaded Archipelago save data.");
		}


		public void LoadArchipelagoGameSettings()
		{
            BuildFileIgnoreList();
            GetPlayerSprite();
            ConfigureDeathLink();
			ShuffleEnemySprites();
            long cruelTimeItems = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.CruelTimeItems, 0);
            EnableCruelTimeItems = (cruelTimeItems == 1);
			long addAlphabetItems = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.AddAlphabetItems, 0);
			AddAlphabetItems = (addAlphabetItems == 1);
			long accessibleAlphabetRando = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.AccessibleAlphabetRando, 1);
			AccessibleAlphabetRando = (accessibleAlphabetRando == 1);
			ChipLocationDisplay = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.ChipLocationDisplay, GGConstants.Archipelago.ChipLocationDisplayIndexes.True);
            string apWorldVersion = GetSlotDataKeyOrDefault(GGConstants.Archipelago.SlotDataKeys.APWorldVersion, "0.1.0 or earlier");
            GGLogger.LogToFile($"AP World version {apWorldVersion}");
        }


		public int GetMappedEnemyID(int entityID)
		{
			if(false == EnemySpriteMapping.ContainsKey(entityID))
			{
				return entityID;
			}

			return EnemySpriteMapping[entityID];
		}


		private void BuildFileIgnoreList()
		{
			LevelFilesToIgnore = [];
			string ignoreFiles = GetSlotDataKeyOrDefault(GGConstants.Archipelago.SlotDataKeys.IgnoreLevelFiles, string.Empty);
			if (false == string.IsNullOrEmpty(ignoreFiles))
			{
				LevelFilesToIgnore = ignoreFiles.Split('|');
			}
		}


		private void GetPlayerSprite()
		{
			try
			{
				GGLogger.DebugLogToFile("Loading player sprite from Archipelago settings...");
				PlayerSpriteIndex = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.PlayerSprite, GGConstants.Archipelago.PlayerSpriteIndexes.Chip);
			}
			catch (Exception error)
			{
				GGLogger.LogException("Error occurred while determining player sprite", error);
				PlayerSpriteIndex = GGConstants.Archipelago.PlayerSpriteIndexes.Chip;
			}
			GGLogger.DebugLogToFile($"Player sprite index set to {PlayerSpriteIndex}");
		}


		private void ConfigureDeathLink()
		{
			DeathLinkService = Session.CreateDeathLinkService();
			DeathLinkService.OnDeathLinkReceived += OnDeathLinkReceived;
			DeathLinkService.EnableDeathLink();

			DeathLinkReceiveProbability = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.DeathLinkReceiveProbability, 0);
			DeathLinkSendProbability = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.DeathLinkSendProbability, 0);
		}


		private void ShuffleEnemySprites()
        {
			EnemySpriteMapping = [];
            long shuffleEnemySprites = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.ShuffleEnemySprites, 0);
			List<int> enemyEntityIDs = [
				GGConstants.ByteCodes.Entities.Ball,
				GGConstants.ByteCodes.Entities.Bug,
				GGConstants.ByteCodes.Entities.BlueTank,
				GGConstants.ByteCodes.Entities.Glider,
				GGConstants.ByteCodes.Entities.Fireball,
				GGConstants.ByteCodes.Entities.Teeth,
				GGConstants.ByteCodes.Entities.Paramecium,
				GGConstants.ByteCodes.Entities.Walker
			];
			List<int> shuffledEnemyIDs = [.. enemyEntityIDs];
            if (shuffleEnemySprites == 1)
            {
                RandomNumberGenerator rng = new()
                {
                    Seed = Session.RoomState.Seed.Hash()
                };

				int n = shuffledEnemyIDs.Count;
				while(n > 1)
				{
					n--;
					int k = rng.RandiRange(0, n);
					(shuffledEnemyIDs[k], shuffledEnemyIDs[n]) = (shuffledEnemyIDs[n], shuffledEnemyIDs[k]);
				}
            }
			for(int i = 0; i < enemyEntityIDs.Count; i++)
			{
				EnemySpriteMapping[enemyEntityIDs[i]] = shuffledEnemyIDs[i];
			}
        }


		private async Task ScoutAPLocations()
		{
			long[] locationIDs = Session.Locations.AllLocations.ToArray();
			ScoutedItems = await Session.Locations.ScoutLocationsAsync(locationIDs);
		}

		#endregion

		#endregion


		/// <summary>
		/// Sets a value on the Archipelago server for a given DataStorage key.
		/// </summary>
		public void SetDataStorageKey(string key, string value)
		{
			Session.DataStorage[key] = value;
		}


		/// <summary>
		/// Returns a slot data value by its corresponding key name.
		/// </summary>
		public T GetSlotDataKeyOrDefault<T>(string key, T defaultValue)
		{
			GGLogger.DebugLogToFile($"Getting slot data key \"{key}\"...");
			object value = SlotData.GetValueOrDefault(key);
			if(value is null)
			{
                GGLogger.LogToFile($"Key \"{key}\" not found in Archipelago slot data. Returning default {defaultValue}");
				return defaultValue;
			}
			GGLogger.DebugLogToFile($"Returning slot data value {value}");
			return (T)value;
		}


		public void SendHintFromHintPanel()
		{
			if(GameData.GameMode != GameMode.Archipelago)
			{
				return;
			}

			int levelIndex = GameData.Level.CurrentLevelIndex;
			Vector2I playerCoordinate = GameData.Level.PlayerCoordinate;
			var locationIDs = ScoutedItems.Keys.ToArray();
            RandomNumberGenerator rng = new()
            {
				// Some arbitrary seed creation. I don't know if this guarantees anything tbh
                Seed = ulong.Parse($"{levelIndex}{playerCoordinate.X}{playerCoordinate.Y}{levelIndex}")
            };
			int locationIndex = rng.RandiRange(0, locationIDs.Length - 1);
			Session.Hints.CreateHints(HintStatus.Unspecified, locationIDs[locationIndex]);
		}


		/// <summary>
		/// Checks if the player has reached their specified goal, and releases
		/// the game if appropriate.
		/// </summary>
		public void CheckForGoal()
		{
			if(IsReleased)
			{
				return;
			}

			if(ScoreGoal > 0 && CurrentTotalScore < ScoreGoal)
			{
				return;
			}

			if(LevelCompletionGoal > 0 && NumLevelsCompleted < LevelCompletionGoal)
			{
				return;
			}

			if(false == string.IsNullOrEmpty(AlphabetGoal) && AlphabetRandoString(AlphabetGoal) != AlphabetGoal)
			{
				return;
			}

			ReleaseGame();
		}


		/// <summary>
		/// Marks the game as released, completing it and sending out all unchecked
		/// locations.
		/// </summary>
		public void ReleaseGame()
		{
			GGLogger.LogToAll("Releasing Archipelago game.");
			Session.SetGoalAchieved();
		}


		public string InaccessibleAlphabetRandoString(string input)
		{
			if(AccessibleAlphabetRando)
			{
				return input;
			}

			return AlphabetRandoString(input);
		}


		/// <summary>
		/// Processes an input string according to the current state of the alphabet randomizer.
		/// This will remove letters that have not yet been received by the player. If the
		/// alphabet randomizer is not enabled, or the player is not playing in Archipelago mode, 
		/// then the original input string will be returned.
		/// </summary>
		public string AlphabetRandoString(string input)
		{
			if(GameData.GameMode != GameMode.Archipelago)
			{
				return input;
			}

			if (DisableAlphabetRando)
			{
				return input;
			}

			if(false == AddAlphabetItems && string.IsNullOrEmpty(AlphabetGoal))
			{
				return input;
			}

			string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
			string uppercase = input.ToUpper();
			string result = string.Empty;
			Dictionary<char, bool> itemReceivedCache = [];
			for(int i = 0; i < uppercase.Length; i++)
			{
				char letter = uppercase[i];
				if(false == letters.Contains(letter))
				{
					// Add special characters, punctuation, and numbers by default
					result += input[i];
					continue;
				}

				if(false == itemReceivedCache.ContainsKey(letter))
				{
					string letterItem = $"Letter {letter}";
					itemReceivedCache[letter] = PlayerReceivedItem(letterItem);
                }

				result += (itemReceivedCache[letter])
					? input[i]
					: "  ";
			}
			return result;
		}


		#region Archipelago Location Methods

		public bool HasLocationBeenChecked(string locationName)
		{
			long locationId = GetLocationIdByName(locationName);
			return IsLocationChecked(locationId);
		}


		public bool IsLocationChecked(long locationId)
		{
			return LocationsChecked.Contains(locationId);
		}


		public bool DoesLocationExist(string locationName)
		{
			return GetLocationIdByName(locationName) > -1;
		}


		public long GetLocationIdByName(string locationName)
		{
			return Session.Locations.GetLocationIdFromName(GameName, locationName);
		}


		public void SendLocationCheck(string locationName)
		{
			GGLogger.DebugLogToFile($"Sending location \"{locationName}\" to Archipelago server...");
			long locationId = GetLocationIdByName(locationName);
			if (locationId == -1)
			{
                GGLogger.LogToFile($"Location \"{locationName}\" not recognized by server.");
				return;
			}

			Session.Locations.CompleteLocationChecks(locationId);
			GGLogger.DebugLogToFile("Successfully sent location to Archipelago server.");
		}

		private void OnLocationChecked(ReadOnlyCollection<long> newLocations)
		{
			LocationsChecked.AddRange(newLocations);
			LocationsChecked = LocationsChecked.Distinct().ToList();
		}

		#endregion


		#region Archipelago Item Methods

		public List<string> GetItemsReceived()
		{
			return ItemsReceived;
		}


		public bool PlayerReceivedItem(string itemName)
		{
			return ItemsReceived.Contains(itemName);
		}


		public ScoutedItemInfo GetItemAtLocationId(long locationId)
		{
			return ScoutedItems.GetValueOrDefault(locationId);
		}


		public ItemFlags? GetItemTypeAtLocation(long locationId)
		{
			return ScoutedItems.GetValueOrDefault(locationId)?.Flags;
		}


		public void ProcessItemUnlocks()
		{
			RedKeyUnlocked = PlayerReceivedItem("Red Key");
			BlueKeyUnlocked = PlayerReceivedItem("Blue Key");
			YellowKeyUnlocked = PlayerReceivedItem("Yellow Key");
			GreenKeyUnlocked = PlayerReceivedItem("Green Key");
			IceSkatesUnlocked = PlayerReceivedItem("Ice Skates");
			FireBootsUnlocked = PlayerReceivedItem("Fire Boots");
			SuctionBootsUnlocked = PlayerReceivedItem("Suction Boots");
			FlippersUnlocked = PlayerReceivedItem("Flippers");
			HelmetUnlocked = PlayerReceivedItem("Helmet");
			SecretEyeUnlocked = PlayerReceivedItem("Secret Eye");
		}


		public bool IsItemUnlocked(int entityID)
		{
			return entityID switch
			{
				GGConstants.ByteCodes.Entities.RedKey => RedKeyUnlocked,
				GGConstants.ByteCodes.Entities.BlueKey => BlueKeyUnlocked,
				GGConstants.ByteCodes.Entities.GreenKey => GreenKeyUnlocked,
				GGConstants.ByteCodes.Entities.YellowKey => YellowKeyUnlocked,
				GGConstants.ByteCodes.Entities.IceSkates => IceSkatesUnlocked,
				GGConstants.ByteCodes.Entities.SuctionBoots => SuctionBootsUnlocked,
				GGConstants.ByteCodes.Entities.FireBoots => FireBootsUnlocked,
				GGConstants.ByteCodes.Entities.Flippers => FlippersUnlocked,
				GGConstants.ByteCodes.Entities.SecretEye => SecretEyeUnlocked,
				GGConstants.ByteCodes.Entities.Helmet => HelmetUnlocked,
				_ => true
			};
		}


		private void ProcessNewItem(string itemName)
		{
			MapItem2 pendingItem = itemName switch
			{
				GGConstants.Archipelago.ItemNames.SingleUseRedKey => new RedKeyItem2(Vector2I.Zero),
				GGConstants.Archipelago.ItemNames.SingleUseBlueKey => new BlueKeyItem2(Vector2I.Zero),
				GGConstants.Archipelago.ItemNames.SingleUseYellowKey => new YellowKeyItem2(Vector2I.Zero),
				GGConstants.Archipelago.ItemNames.SingleUseGreenKey => new GreenKeyItem2(Vector2I.Zero),
				GGConstants.Archipelago.ItemNames.SingleUseIceSkates => new IceSkatesItem2(Vector2I.Zero),
				GGConstants.Archipelago.ItemNames.SingleUseFireBoots => new FireBootsItem2(Vector2I.Zero),
				GGConstants.Archipelago.ItemNames.SingleUseSuctionBoots => new SuctionBootsItem2(Vector2I.Zero),
				GGConstants.Archipelago.ItemNames.SingleUseFlippers => new FlippersItem2(Vector2I.Zero),
				GGConstants.Archipelago.ItemNames.SingleUseHelmet => new HelmetItem2(Vector2I.Zero),
				GGConstants.Archipelago.ItemNames.SingleUseSecretEye => new SecretEyeItem2(Vector2I.Zero),
				_ => null
			};
			if(pendingItem is not null)
			{
				PendingItems.Add(pendingItem);
				return;
			}

			OnItemReceived.Invoke(itemName);
		}


		private void OnItemAddedToQueue(ReceivedItemsHelper helper)
		{
			var itemInfo = helper.DequeueItem();
			while(itemInfo is not null) {
				if(InitialProcessingComplete)
				{
					ProcessNewItem(itemInfo.ItemName);
				}
				itemInfo = helper.DequeueItem();
			}
			ItemsReceived = helper.AllItemsReceived
				.Select(e => Session.Items.GetItemName(e.ItemId))
				.ToList();
			ProcessItemUnlocks();
		}

		#endregion


		#region DeathLink Methods

		/// <summary>
		/// Sends a death link message to the Archipelago server.
		/// </summary>
		public void SendDeathLinkMessage()
		{
			try
			{
				if(GameData.GameMode != GameMode.Archipelago)
				{
					return;
				}

                GGLogger.LogToFile("Processing player death through death link system...");
				if(DeathLinkSendProbability == 0)
				{
                    GGLogger.LogToFile("death_link_send_probability is set to 0, no action done.");
					return;
				}

				if (IsProcessingDeathLink)
				{
                    GGLogger.LogToFile("Current death was caused by an incoming death link message, no action done.");
					return;
				}

				RandomNumberGenerator rng = new();
				double randomValue = 100 * rng.Randf();
				if(randomValue > DeathLinkSendProbability)
                {
                    GGLogger.LogToFile($"Outgoing message not sent. Generated value {randomValue} is greater than the set probability {DeathLinkSendProbability}.");
                    return;
				}

                GGLogger.LogToFile($"Sending death link message. Generated value {randomValue} is within the set probability {DeathLinkSendProbability}.");
                DeathLinkData deathLinkData = new(SlotName);
				DeathLinkService.SendDeathLink(deathLinkData);
			}
			catch (Exception error)
			{
                GGLogger.LogException("Error occurred while sending death link message to server", error);
			}
		}


		private void OnDeathLinkReceived(DeathLinkData deathLink)
		{
			try
			{
				GGLogger.DebugLogToFile("Processing incoming death link message...");
				GGLogger.LogToFile($"Death Link message received from {deathLink.Source}");
				if(DeathLinkReceiveProbability == 0)
				{
					GGLogger.LogToFile("death_link_receive_probability is set to 0, no action done.");
					return;
				}

				RandomNumberGenerator rng = new();
				double randomValue = 100 * rng.Randf();
				if(randomValue > DeathLinkReceiveProbability)
				{
					GGLogger.LogToFile($"Ignoring death link message. Generated value {randomValue} is greater than the set probability {DeathLinkReceiveProbability}.");
					return;
				}

				GGLogger.LogToFile($"Processing death link message. Generated value {randomValue} is within the set probability {DeathLinkReceiveProbability}.");
				IsProcessingDeathLink = true;
				string deathMessage = $"Ooops! {deathLink.Source} has died!";
				OnDeathMessage.Invoke(deathMessage);
			}
			catch(Exception error)
			{
				GGLogger.LogException("Error occurred while processing death link message", error);
			}
		}


		#endregion
	}
}
