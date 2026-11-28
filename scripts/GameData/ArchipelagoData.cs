using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.Models;
using GalaxyGauntlet.scripts.SaveData;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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

		public long DeathLinkSendProbability = 0;


		public long DeathLinkReceiveProbability = 0;

		/// <summary>
		/// Is the game currently processing an incoming death link command? Prevents death link loops.
		/// </summary>
		public bool IsProcessingDeathLink = false;

		/// <summary>
		/// Should Time Penalty and Time Bonus items take effect on untimed levels?
		/// </summary>
		public bool EnableCruelTimeItems = false;

		/// <summary>
		/// Determines how a chip should display ingame if it is an Archipelago location.
		/// </summary>
		public long ChipLocationDisplay = 0;

		public int NumLevelsCompleted = 0;

		public long PlayerSpriteIndex = GGConstants.Archipelago.PlayerSpriteIndexes.Player;

		/// <summary>
		/// A list of level file names to ignore when displaying the level select list.
		/// This list is defined in the APWorld file and stored in game's slot data.
		/// </summary>
		public string[] LevelFilesToIgnore = [];

		public int[] ScoreThresholds = [];

		/// <summary>
		/// The list of single-use items the player has received. The player receives
		/// these items when they are in a level.
		/// </summary>
		public List<MapItem2> PendingItems = [];

		private bool InitialProcessingComplete = false;
		private DeathLinkService DeathLinkService = null;
		private List<string> ItemsReceived = [];
		private List<long> LocationsChecked = [];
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
				return GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.LevelCompletionGoal, 0);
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
			PlayerSpriteIndex = GGConstants.Archipelago.PlayerSpriteIndexes.Player;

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
				BuildFileIgnoreList();
				GetPlayerSprite();
				ConfigureDeathLink();
				LoadScoreThresholds();
				long cruelTimeItems = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.CruelTimeItems, 0);
				EnableCruelTimeItems = (cruelTimeItems == 1);
				ChipLocationDisplay = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.ChipLocationDisplay, GGConstants.Archipelago.ChipLocationDisplayIndexes.True);
                await ScoutAPLocations();
				FileLogger.QuietLogMessage("Successfully connected to Archipelago server");
				InitialProcessingComplete = true;
			}
			catch (Exception e)
			{
				FileLogger.LogException("Error attempting to connect to Archipelago server", e);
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
				await Session.Socket.DisconnectAsync();
				Reset();
			}
			catch (Exception e)
			{
				FileLogger.LogException("Error disconnecting from Archipelago server", e);
			}
		}


		#region Socket Events

		private void OnSocketOpened()
		{
			FileLogger.QuietLogMessage("Socket opened");
		}


		private void OnSocketClosed(string reason)
		{
			FileLogger.QuietLogMessage($"Socket closed with reason {reason}");
		}


		private void OnSocketError(Exception e, string message)
		{
			FileLogger.LogException($"Socket error occurred: {message}", e);
		}

		#endregion


		#region Connection Helper Methods

		private void BuildSession(string server, int port)
		{
			Session = ArchipelagoSessionFactory.CreateSession(server, port);
			Session.Socket.SocketOpened += OnSocketOpened;
			Session.Socket.SocketClosed += OnSocketClosed;
			Session.Socket.ErrorReceived += OnSocketError;
			Session.Locations.CheckedLocationsUpdated += OnLocationChecked;
			Session.Items.ItemReceived += OnItemAddedToQueue;
		}


		private void ConnectToServer(string gameName, string slotName, string password)
		{
			var loginResult = Session.TryConnectAndLogin(gameName, slotName, ItemsHandlingFlags.AllItems, password: password, tags: ["AP"]);
			if (false == loginResult.Successful)
			{
				var loginFailure = (LoginFailure)loginResult;
				string exceptionMessage = $"The following errors occurred while attempting to connect:";
				if (loginFailure.Errors.Length > 0)
				{
					exceptionMessage += $"\r\n{loginFailure.Errors.Join("\r\n")}";
					FileLogger.LogException("Error connecting to Archipelago server", new(exceptionMessage));

					throw new(loginFailure.Errors[0]);
				}

				throw new("Unexpected error occurred while connecting to Archipelago server.");
			}

			SlotData = ((LoginSuccessful)loginResult).SlotData;
		}


		private async Task LoadGameSaveFromSlotData()
		{
			SaveSlot apSaveSlot = new(GGConstants.SaveSlotNames.Archipelago);
			var saveData = Session.DataStorage[GGConstants.Archipelago.SlotDataKeys.SaveData];
			string saveDataJson = $"{await saveData.GetAsync()}";
			if (false == string.IsNullOrEmpty(saveDataJson))
			{
				apSaveSlot = JsonSerializer.Deserialize<SaveSlot>(saveDataJson);
			}
			SaveData.SaveData.WriteSaveSlot(apSaveSlot);
		}


		private void BuildFileIgnoreList()
		{
			LevelFilesToIgnore = [];
			string ignoreFiles = SlotData[GGConstants.Archipelago.SlotDataKeys.IgnoreLevelFiles].ToString();
			if (false == string.IsNullOrEmpty(ignoreFiles))
			{
				LevelFilesToIgnore = ignoreFiles.Split('|');
			}
		}


		private void GetPlayerSprite()
		{
			try
			{
				PlayerSpriteIndex = (long)SlotData[GGConstants.Archipelago.SlotDataKeys.PlayerSprite];
			}
			catch (Exception e)
			{
				GD.Print(e.Message);
				PlayerSpriteIndex = GGConstants.Archipelago.PlayerSpriteIndexes.Player;
			}
		}


		private void ConfigureDeathLink()
		{
			DeathLinkService = Session.CreateDeathLinkService();
			DeathLinkService.OnDeathLinkReceived += OnDeathLinkReceived;
			DeathLinkService.EnableDeathLink();

			DeathLinkReceiveProbability = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.DeathLinkReceiveProbability, 0);
			DeathLinkSendProbability = GetSlotDataKeyOrDefault<long>(GGConstants.Archipelago.SlotDataKeys.DeathLinkSendProbability, 0);
		}


		private void LoadScoreThresholds()
		{
            ScoreThresholds = [];
            try
            {
                string scoreThresholdsString = GetSlotDataKeyOrDefault(GGConstants.Archipelago.SlotDataKeys.ScoreThresholds, "[]");
                string[] values = scoreThresholdsString.Replace("[", string.Empty).Replace("]", string.Empty).Split(",", StringSplitOptions.RemoveEmptyEntries);
                ScoreThresholds = values.Select(e => int.Parse(e)).ToArray();
            }
            catch (Exception e)
            {
                FileLogger.LogException("Error loading score thresholds", e);
            }
        }


		private async Task ScoutAPLocations()
		{
			long[] locationIDs = [.. Session.Locations.AllLocations];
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
			object value = SlotData.GetValueOrDefault(key);
			if(value is null)
			{
				FileLogger.QuietLogMessage($"Key \"{key}\" not found in Archipelago slot data.");
				return defaultValue;
			}
			return (T)value;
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

			if(ScoreGoal == 0 && LevelCompletionGoal == 0)
			{
				// No automatic goal.
				// TODO: Implement "complete all levels" fallback goal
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

			ReleaseGame();
		}


		/// <summary>
		/// Marks the game as released, completing it and sending out all unchecked
		/// locations.
		/// </summary>
		public void ReleaseGame()
		{
			Session.SetGoalAchieved();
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
			long locationId = GetLocationIdByName(locationName);
			if (locationId == -1)
			{
				FileLogger.QuietLogMessage($"Location \"{locationName}\" not recognized");
				return;
			}

			Session.Locations.CompleteLocationChecks(locationId);
		}

		private void OnLocationChecked(ReadOnlyCollection<long> newLocations)
		{
			LocationsChecked.AddRange(newLocations);
			LocationsChecked = LocationsChecked.Distinct().ToList();
		}

		#endregion


		#region Archipelago Item Methods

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
				FileLogger.QuietLogMessage("Processing player death through death link system...");
				if(DeathLinkSendProbability == 0)
				{
					FileLogger.QuietLogMessage("death_link_send_probability is set to 0, no action done.");
					return;
				}

				if (IsProcessingDeathLink)
				{
					FileLogger.QuietLogMessage("Current death was caused by an incoming death link message, no action done.");
					return;
				}

				RandomNumberGenerator rng = new();
				double randomValue = 100 * rng.Randf();
				if(randomValue > DeathLinkSendProbability)
                {
                    FileLogger.QuietLogMessage($"Outgoing message not sent. Generated value {randomValue} is greater than the set probability {DeathLinkSendProbability}.");
                    return;
				}

                FileLogger.QuietLogMessage($"Sending death link message. Generated value {randomValue} is within the set probability {DeathLinkSendProbability}.");
                DeathLinkData deathLinkData = new(SlotName);
				DeathLinkService.SendDeathLink(deathLinkData);
			}
			catch (Exception e)
			{
				FileLogger.LogException("Error sending death link message to server", e);
			}
		}


		private void OnDeathLinkReceived(DeathLinkData deathLink)
		{
			FileLogger.QuietLogMessage($"Death Link message received from {deathLink.Source}");
			if(DeathLinkReceiveProbability == 0)
			{
				FileLogger.QuietLogMessage("death_link_receive_probability is set to 0, no action done.");
				return;
			}

            RandomNumberGenerator rng = new();
            double randomValue = 100 * rng.Randf();
			if(randomValue > DeathLinkReceiveProbability)
			{
				FileLogger.QuietLogMessage($"Ignoring death link message. Generated value {randomValue} is greater than the set probability {DeathLinkReceiveProbability}.");
				return;
			}

			FileLogger.QuietLogMessage($"Processing death link message. Generated value {randomValue} is within the set probability {DeathLinkReceiveProbability}.");
			IsProcessingDeathLink = true;
			string deathMessage = $"Ooops! {deathLink.Source} has died!";
			OnDeathMessage.Invoke(deathMessage);
		}


		#endregion
	}
}
