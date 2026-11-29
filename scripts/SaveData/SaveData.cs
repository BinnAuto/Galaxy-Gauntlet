using System;
using System.Linq;
using System.Text.Json;

namespace GalaxyGauntlet.scripts.SaveData
{
    public static class SaveData
    {
        public static SaveDataInstance Instance;

        private const string SaveDataPath = "user://savedata.gg";

        public static void Load()
        {
            GGLogger.DebugLogToFile("Loading save data...");
            Instance = new();
            if(false == Godot.FileAccess.FileExists(SaveDataPath))
            {
                GGLogger.LogToAll("Creating save data file.");
                Save();
                return;
            }

            using var file = Godot.FileAccess.Open(SaveDataPath, Godot.FileAccess.ModeFlags.Read);
            string saveContent = file.GetAsText();
            Instance = JsonSerializer.Deserialize<SaveDataInstance>(saveContent);
            GGLogger.LogToAll("Save data instance created.");
        }


        public static bool SaveSlotExists(string slotName)
        {
            return FindSlotIndex(slotName) != -1;
        }


        public static SaveSlot GetSaveSlot(string slotName)
        {
            GGLogger.DebugLogToFile($"Finding save slot \"{slotName}\"...");
            int index = FindSlotIndex(slotName);
            if(index == -1)
            {
                GGLogger.DebugLogToFile($"Save slot \"{slotName}\" not found.");
                return null;
            }

            var result = Instance.SaveSlots[index];
            GGLogger.DebugLogToFile("Save slot found.");
            return result;
        }


        public static void WriteSaveSlot(SaveSlot saveSlot)
        {
            GGLogger.DebugLogToFile($"Saving save slot \"{saveSlot.SlotName}\" to instance...");
            int index = FindSlotIndex(saveSlot.SlotName);
            if (index == -1)
            {
                GGLogger.DebugLogToFile($"Save slot \"{saveSlot.SlotName}\" not found on instance. Appending...");
                Instance.SaveSlots = Instance.SaveSlots.Append(saveSlot).ToArray();
            }
            else
            {
                Instance.SaveSlots[index] = saveSlot;
            }
            Save();
        }


        public static void DeleteSaveSlot(string slotName)
        {
            GGLogger.DebugLogToFile($"Deleting save slot \"{slotName}\"...");
            Instance.SaveSlots = Instance.SaveSlots.Where(e => e.SlotName != slotName).ToArray();
            Save();
            GGLogger.DebugLogToFile($"Successfully deleted save slot \"{slotName}\".");
        }


        public static void Save()
        {
            try
            {
                GGLogger.DebugLogToFile("Saving save data instance...");
                string saveData = Common.Global.ToJson(Instance);
                using var file = Godot.FileAccess.Open(SaveDataPath, Godot.FileAccess.ModeFlags.Write);
                file.StoreString(saveData);
                GGLogger.LogToAll("Successfully saved SaveData instance.");
            }
            catch(Exception error)
            {
                GGLogger.LogException("Error occurred while writing save data instance", error);
            }
        }


        private static int FindSlotIndex(string slotName)
        {
            return Instance.FindSlotIndex(slotName);
        }
    }
}
