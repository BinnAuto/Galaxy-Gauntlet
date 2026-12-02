# Game Customization
As of version 0.1.0, Galaxy Gauntlet allows players to modify some visual and audio aspects of the game by adding files in the ```custom``` folder.

## Images
Like many games, the sprite images in Galaxy Gauntlet are pulled from a single sprite sheet, in 32x32 pixel chunks. These sprites can be overwritten by creating a file at ``custom/images/sprites.png``. The expected sprite layout is identical to the sprite sheet for Chip's Challenge 1 or 2 on Steam. This means, with some minor editing*, that file can be added directly to Galaxy Gauntlet to bring back the classic look.

The Archipelago item icons can similarly be customized by adding a file at ``custom/images/archipelago.png``. You can use the image below to give the icons the familiar Windows look, or you can use it as a layout reference to make your own.

<img width="64" height="64" alt="image" src="https://github.com/user-attachments/assets/cfda170d-1224-4bac-911d-c70519e74691" />

## Music
Galaxy Gauntlet does not come with its own music, but it does support loading custom MP3** files from the folders in ``custom/music``. The game will randomly select a file to play, and then automatically play another random file once that file is completed. The different subfolders indicate which screens will play the contained music files:

 - ``game`` - Files in this folder will only be played when the player is in a level.
 - ``level_select`` - Files in this folder will only be played when the player is on the level select screen.
 - ``menu`` - Files in this folder will only be played when the player is on the title menu or other menu screens.
 - Music files in the root ``custom/music`` folder are added to all three music pools.

## Sound Effects
Similar to music, Galaxy Gauntlet does not have its own sound effects, but it can load MP3** files. Custom sound effect files can be put in the ``custom/audio`` folder. Sound effects can be designated by the file name's prefix, and multiple files can exist in the folder that share the same prefix; Galaxy Gauntlet will randomly pick one to play when needed.

The prefix names are as follows:
 - ``BOOM`` - Sound played when a red bomb explodes; or when the player dies from a red bomb, defaulting to files starting with ``BUMMER`` if no files are found.
 - ``BUMMER`` - Sound played when the player dies.
 - ``BUTTON`` - Sound played when a button is pressed.
 - ``CHIP`` - Sound played when the player picks up a Chip item, defaulting to files starting with ``ITEM`` if no files are found.
 - ``DOOR`` - Sound played when the player opens a key door.
 - ``FIRE`` - Sound played when the player dies from a fire tile, defaulting to files starting with ``BUMMER`` if no files are found.
 - ``ITEM`` - Sound played when the player picks up an item.
 - ``SPLASH`` - Sound played when a monster dies from a water tile; or when the player dies from water, defaulting to files starting with ``BUMMER`` if no files are found.
 - ``BLUE_TELEPORT`` - Sound played when an entity reaches a blue teleporter tile, defaulting to files starting with ``TELEPORT`` if no files are found.
 - ``TELEPORT`` - Sound played when an entity reaches a teleporter tile.
 - ``UNLOCK_DOOR`` - Sound played when the player opens a key door, defaulting to files starting with ``DOOR`` if no files are found.
 - ``WIN`` - Sound played when the player reaches the exit tile.

## Remarks
**The Chip's Challenge sprite sheet does not have transparency, which would make a majority of the map look green if it were imported directly into Galaxy Gauntlet. Remove this green background in an image editor to make the sprites appear correctly. It is a goal in a future version of Galaxy Gauntlet to handle this issue automatically.*

***There is limited support for loading WAV files, but only under specific conditions. Because of this, there is no guarantee that these files will be played correctly. It is a goal in a future version of Galaxy Gauntlet to fully support WAV files.*
