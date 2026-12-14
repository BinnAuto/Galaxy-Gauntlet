using Godot;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks.Sources;

namespace GalaxyGauntlet.Common
{
    public static class Global
    {
        private static readonly double VolumeMultiplier = 0.015;


        public static string ToJson(object value)
        {
            var jsonDocument = JsonSerializer.SerializeToDocument(value);
            using MemoryStream mStream = new();
            Utf8JsonWriter writer = new(mStream, new() { Indented = true });
            jsonDocument.WriteTo(writer);
            writer.Flush();
            string json = Encoding.UTF8.GetString(mStream.ToArray());
            mStream.Dispose();
            return json;
        }


        public static string[] GetLevelList(GameMode gameMode)
        {
            return gameMode switch
            {
                GameMode.Archipelago => GetLevelList("archipelago"),
                _ => GetLevelList(),
            };
        }


        public static string[] GetLevelList()
        {
            return GetLevelList(string.Empty);
        }


        public static string[] GetLevelList(string subDirectoryOverride)
        {
            string localLevelPath = "./levels";
            Directory.CreateDirectory(localLevelPath);
            string fileSourcePath = localLevelPath;
            if(false == string.IsNullOrEmpty(subDirectoryOverride))
            {
                string subDirectory = $"{localLevelPath}/{subDirectoryOverride}";
                GGLogger.DebugLogToFile($"Searching for override folder {subDirectory}");
                if(Directory.Exists(subDirectory))
                {
                    GGLogger.DebugLogToFile("Override folder found.");
                    fileSourcePath = subDirectory;
                }
                else
                {
                    GGLogger.DebugLogToFile("Override folder not found.");
                }
            }
            fileSourcePath = Path.GetFullPath(fileSourcePath);
            GGLogger.DebugLogToFile($"Searching for C2M map files in {fileSourcePath}");
            string[] files = Directory.GetFiles(fileSourcePath, "*.c2m", SearchOption.AllDirectories);
            return files;
        }


        public static void SetBusVolume(string busName, double value)
        {
            GGLogger.DebugLogToFile($"Setting volume of audio bus \"{busName}\" to {value}.");
            int busIndex = AudioServer.GetBusIndex(busName);
            if(busIndex < 0)
            {
                GGLogger.DebugLogToFile($"Audio bus not found.");
                return;
            }

            value *= VolumeMultiplier;
            AudioServer.SetBusVolumeLinear(busIndex, (float)value);
            GGLogger.DebugLogToFile("Successfully set audio bus volume.");
        }
    }
}
