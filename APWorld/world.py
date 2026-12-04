from collections.abc import Mapping
from typing import Any
import random
from BaseClasses import Tutorial
from worlds.AutoWorld import World, WebWorld
from .game_data import level_names
from .locations import all_locations
from . import items, locations, regions, rules, options as cc_options

class ChipsChallengeWebWorld(WebWorld):
    game = "Chip's Challenge"
    theme = "grassFlowers"
    setup_en = Tutorial(
        "Multiworld Setup Guide",
        "A guide to setting up Chip's Challenge for Multiworld.",
        "English",
        "setup_en.md",
        "setup/en",
        ["BinnAuto"]
    )

class ChipsChallengeWorld(World):
    # Chip's Challenge is a top-down tile-based puzzle video game originally published in 1989
    # by Epyx for the Atari Lynx, but has been ported to other systems.
    # This implementation approximates the version of the game released for Windows 3.1
    game = "Chip's Challenge"
    web = ChipsChallengeWebWorld()
    options_dataclass = cc_options.ChipsChallengeOptions
    options: cc_options.ChipsChallengeOptions
    origin_region_name = "Main Game"
    location_name_to_id = locations.location_name_to_id
    item_name_to_id = items.item_name_to_id

    def create_regions(self) -> None:
        regions.create_and_connect_regions(self)
        locations.create_all_locations(self)

    def set_rules(self) -> None:
        rules.set_all_rules(self)

    def create_items(self) -> None:
        items.create_all_items(self)
        item_name, _ = random.choice(list(items.base_levels.items()))
        self.push_precollected(self.create_item(item_name))

    def create_item(self, item_name:str) -> items.ChipsChallengeItem:
        item = items.all_items[item_name]
        return items.create_item(self, item_name, item.classification, item.code)

    def get_filler_item_name(self) -> str:
        return "Filler"

    def fill_slot_name(self) -> Mapping[str, Any]:
        return {}

    def fill_slot_data(self):
        slot_data = {option_name: getattr(self.options, option_name).value for option_name in self.options.__dict__.keys()}
        slot_data["level_hash"] = "c397123dc964a413a130488368371d4178c2a8009165d56ef2ad7e7dae0b37ae"
        slot_data["ap_world_version"] = "0.1.1"
        slot_data["ignore_level_files"] = "map001c.c2m|map007b.c2m"
        slot_data["total_level_count"] = len(level_names)
        return slot_data
