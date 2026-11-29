using System.Linq;

namespace GalaxyGauntlet.scripts
{
    public static partial class LevelLoader
    {
        public static void LoadPACKStage()
        {
            try
            {
                GGLogger.LogToFile("Processing level PACK segment...");
                int sectionLength = GetSectionLength();
                byte[] packBytes = _fileBytes.SkipAndTake(_currentIndex, sectionLength);
                int currentPackIndex = 0;

                // Get list size
                byte[] uncompressedListSizeBytes = packBytes.SkipAndTake(0, 2);
                currentPackIndex += 2;
                int uncompressedListSize = ConvertToInt(uncompressedListSizeBytes);
                int firstDataBlockLength = packBytes[currentPackIndex++];
                if (firstDataBlockLength < 2)
                {
                    GGLogger.LogToFile($"Unexpected first data block length {firstDataBlockLength}");
                    return;
                }

                // Get map size
                int mapSizeX = packBytes[currentPackIndex++];
                int mapSizeY = packBytes[currentPackIndex++];
                GameData.Map.SetDimensions(mapSizeX, mapSizeY);

                byte[] uncompressedMap = PACKDecoder.Decode(packBytes);
                GameData.Map.FileBytes = uncompressedMap;
                DebugPrintMap(uncompressedMap);

                // Required chip count is derived from map data
                int requiredChips = 0;
                foreach (var data in uncompressedMap)
                {
                    if (data == GGConstants.ByteCodes.Entities.Chip)
                    {
                        requiredChips++;
                    }
                }
                GameData.Level.ChipsRequired = requiredChips;
                GGLogger.LogToFile("Successfully processed PACK segment.");
            }
            catch(Exception error)
            {
                GGLogger.LogException("Error occurred while processing PACK segment", error);
            }
        }


        private static void DebugPrintMap(byte[] uncompressedMap)
        {
            if(false == GGLogger.IsInDebugMode)
            {
                return;
            }

            bool doContinue = true;
            int skipAmount = 0;
            int mapDimension = 32;
            while(doContinue)
            {
                var entitiesToPrint = uncompressedMap.SkipAndTake(skipAmount * mapDimension, mapDimension);
                doContinue = (entitiesToPrint.Length == mapDimension);
                GGLogger.DebugLogToFile(entitiesToPrint.Select(e => e.ToString("x2")).ToArray().Join(", "));
                skipAmount++;
            }
        }
    }
}
