using GalaxyGauntlet.Common;

namespace GalaxyGauntlet.APWorldGen.CodeGen
{
    public static partial class APWorldCodeGen
    {
        public static void GenerateInitFile()
        {
            GGLogger.LogToFile("Creating __init__.py...");
            WriteFileContents("__init__.py", [$"from .world import {ClassPrefix}World"]);
            GGLogger.LogToFile("File created");
        }
    }
}
