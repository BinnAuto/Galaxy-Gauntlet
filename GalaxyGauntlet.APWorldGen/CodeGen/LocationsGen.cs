using GalaxyGauntlet.Common;

namespace GalaxyGauntlet.APWorldGen.CodeGen
{
    public static partial class APWorldCodeGen
    {
        public static void GenerateLocationsClass()
        {
            FileLogger.QuietLogMessage("Creating locations.py...");
            // TODO: Python code needs to be updated to mimic itemsgen, allowing
            // for location_name_to_id to work correctly
            List<string> fileLines = [
                "from __future__ import annotations",
                "from typing import TYPE_CHECKING",
                "from BaseClasses import Location",
                "from .game_data import game_data, required_locations, chip_locations, score_locations",
                "import random",
                "",
                "if TYPE_CHECKING:",
                $"    from .world import {ClassPrefix}World",
                "",
                "all_locations: dict[str, int] = {}",
                "location_name_to_id:dict[str, int] = { key: value for key, value in {**required_locations, **chip_locations, **score_locations}.items()}",
                "",
                $"class {ClassPrefix}Location(Location):",
                $"    game = \"{GameName.Replace("\"", "\\\"")}\"",
                "",
                "def get_location_names_with_ids(location_names: list[str]) -> dict[str, int | None]:",
                "    return {l: all_locations[l] for l in location_names}",
                "",
                $"def create_all_locations(world: {ClassPrefix}World) -> None:",
                "    all_locations.clear()",
                "    main_world = world.get_region(\"Main Game\")",
                "    ## Add score threshold locations",
                "    for score in score_locations:",
                "        main_game_region = world.get_region(\"Main Game\")",
                "        all_locations[score] = location_name_to_id[score]",
                "        main_game_region.add_locations(get_location_names_with_ids([score]))",
                "",
                "    ## Add level completion locations",
                "    for level in game_data[\"levels\"]:",
                "        level_name = f\"Map {level[\"level_number\"]} - {level[\"level_name\"]}\"",
                "        complete_level_name = f\"Complete {level_name}\"",
                "        no_resets_level_name = f\"{complete_level_name} (No Resets)\"",
                "",
                "        ## Add check for completing the level",
                "        level_region = world.get_region(level_name)",
                "        all_locations[complete_level_name] = location_name_to_id[complete_level_name]",
                "        level_region.add_locations(get_location_names_with_ids([complete_level_name]))",
                "",
                "        ## Add check for completing the level with no death or reset",
                "        all_locations[no_resets_level_name] = location_name_to_id[no_resets_level_name]",
                "        level_region.add_locations(get_location_names_with_ids([no_resets_level_name]))",
                "",
                "        ## Add chip checks from each level",
                "        if world.options.maximum_chip_locations_per_level > 0:",
                "            random.shuffle(level[\"chip_locations\"])",
                "            i:int = 0",
                "            for chip_location in level[\"chip_locations\"]:",
                "                if i == world.options.maximum_chip_locations_per_level:",
                "                    break",
                "                chip_location_name = f\"{level_name} Chip {chip_location}\"",
                "                all_locations[chip_location_name] = location_name_to_id[chip_location_name]",
                "                level_region.add_locations(get_location_names_with_ids([chip_location_name]))",
                "                i += 1",
                ""
            ];

            WriteFileContents("locations.py", fileLines);
            FileLogger.QuietLogMessage("File created");
        }
    }
}
