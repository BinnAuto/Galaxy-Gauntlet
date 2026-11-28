using GalaxyGauntlet.Common;

namespace GalaxyGauntlet.APWorldGen.CodeGen
{
    public static partial class APWorldCodeGen
    {
        public static int[] ScoreThresholds = [];

        public static void GenerateLevelData()
        {
            FileLogger.QuietLogMessage("Creating game_data.py...");
            List<string> levelData = [
                "game_data = \\"
            ];
            List<string> gameItems = [
                "game_items = {"
            ];
            List<string> levelNames = [
                "level_names = {"
            ];
            List<string> requiredLocations = [
                "required_locations = {"
            ];
            List<string> chipLocations = [
                "chip_locations = {"
            ];
            List<string> scoreLocations = [
                "score_locations = {"
            ];

            int locationId = 1000000;
            List<string> requiredItemsFound = [];
            int levelIndex = 1;
            foreach (var level in LevelDataSet.Levels)
            {
                requiredLocations.AddRange([
                    $"    \"Complete Map {levelIndex} - {level.LevelName}\": {locationId++},",
                    $"    \"Complete Map {levelIndex} - {level.LevelName} (No Resets)\": {locationId++},"
                ]);
                foreach (var requiredItem in level.ItemsPresent)
                {
                    if (false == requiredItemsFound.Contains(requiredItem))
                    {
                        gameItems.AddRange([
                            $"    \"{requiredItem}\": {locationId++},"
                        ]);
                        requiredItemsFound.Add(requiredItem);
                    }
                }

                foreach (var chip in level.ChipLocations)
                {
                    chipLocations.Add($"    \"Map {levelIndex} - {level.LevelName} Chip {chip}\": {locationId++},");
                }
                levelNames.Add($"    \"Map {levelIndex} - {level.LevelName}\": {locationId++},");
                levelIndex++;
            }

            #region Build Total Score Locations

            List<int> scoreThresholds = [];
            int totalLevels = levelIndex - 1;
            decimal denominator = (2 * requiredItemsFound.Count);
            for (int i = 0; i < denominator - 1; i++)
            {
                int scoreThreshold = (int)((i + 1) * MinimumScore / denominator);
                int factorOfTen = (int)Math.Log10(scoreThreshold);
                if(factorOfTen > 1)
                {
                    int multiplier = (int)Math.Pow(10, factorOfTen - 1);
                    scoreThreshold = (int)(multiplier * Math.Round((decimal)scoreThreshold / multiplier));
                }
                scoreThresholds.Add(scoreThreshold);
                scoreLocations.Add($"    \"Score {scoreThreshold:N0}\": {locationId++},");
            }
            ScoreThresholds = scoreThresholds.ToArray();
            
            #endregion

            string json = Global.ToJson(LevelDataSet);
            levelData.Add(json);

            // Remove trailing comma off of last item in list
            levelData[^1] = levelData[^1][..^1];
            gameItems[^1] = gameItems[^1][..^1];
            levelNames[^1] = levelNames[^1][..^1];
            requiredLocations[^1] = requiredLocations[^1][..^1];
            chipLocations[^1] = chipLocations[^1][..^1];
            scoreLocations[^1] = scoreLocations[^1][..^1];

            // Close dict objects
            levelData.AddRange(["}", ""]);
            gameItems.AddRange(["}", ""]);
            levelNames.AddRange(["}", ""]);
            requiredLocations.AddRange(["}", ""]);
            chipLocations.AddRange(["}", ""]);
            scoreLocations.Add("}");

            List<string> fileLines = [];
            fileLines.AddRange(levelData);
            fileLines.AddRange(gameItems);
            fileLines.AddRange(levelNames);
            fileLines.AddRange(requiredLocations);
            fileLines.AddRange(chipLocations);
            fileLines.AddRange(scoreLocations);
            WriteFileContents("game_data.py", fileLines);
            FileLogger.QuietLogMessage("File created");
        }
    }
}
