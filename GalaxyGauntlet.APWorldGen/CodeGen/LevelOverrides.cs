using GalaxyGauntlet.Common;
using System.Text.Json;

namespace GalaxyGauntlet.APWorldGen.CodeGen
{
    public static partial class APWorldCodeGen
    {
        public static LevelOverrides LevelOverrides { get; set; }

        public static void LoadLevelOverrides()
        {
            try
            {
                LevelOverrides = new()
                {
                    Overrides = []
                };
                string overrideFile = "./leveloverrides.json";
                if(false == File.Exists(overrideFile))
                {
                    GGLogger.LogToFile($"Override file {overrideFile} not found");
                    return;
                }

                string json = File.ReadAllText(overrideFile);
                LevelOverrides = JsonSerializer.Deserialize<LevelOverrides>(json);
            }
            catch(Exception e)
            {
                GGLogger.LogToFile($"Error loading level overrides file. Continuing without override configuration.");
                GGLogger.LogToFile(e.Message);
                GGLogger.LogToFile(e.StackTrace);
                LevelOverrides = new() { Overrides = [] };
            }
        }
    }
}
