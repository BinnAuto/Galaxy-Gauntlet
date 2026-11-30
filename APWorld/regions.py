from __future__ import annotations
from typing import TYPE_CHECKING
from BaseClasses import Region
from .game_data import game_data

if TYPE_CHECKING:
    from .world import ChipsChallengeWorld

def create_and_connect_regions(world: ChipsChallengeWorld) -> None:
    create_all_regions(world)
    connect_regions(world)

def create_all_regions(world: ChipsChallengeWorld) -> None:
    world.multiworld.regions += [Region("Main Game", world.player, world.multiworld)]
    for level in game_data["levels"]:
        level_name = f"Map {level["level_number"]} - {level["level_name"]}"
        world.multiworld.regions += [Region(level_name, world.player, world.multiworld)]

def connect_regions(world: ChipsChallengeWorld) -> None:
    main_game = world.get_region("Main Game")
    for level in game_data["levels"]:
        level_name = f"Map {level["level_number"]} - {level["level_name"]}"
        level_region = world.get_region(level_name)
        main_game.connect(level_region, f"Main to {level_name}")
