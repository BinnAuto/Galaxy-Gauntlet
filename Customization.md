# Game Customization
As of version 0.1.0, Galaxy Gauntlet allows players to modify some visual and audio aspects of the game by adding files in the ```custom``` folder.

## Images

#### Sprite replacement
Like many games, the sprite images in Galaxy Gauntlet are pulled from a single sprite sheet, in 32x32 pixel chunks. These sprites can be overwritten by creating a file at ``custom/images/sprites.png``. The expected sprite layout is identical to the sprite sheet for Chip's Challenge 1 or 2 on Steam. This means, with some minor editing*, that file can be added directly to Galaxy Gauntlet to bring back the classic look.

The Archipelago item icons can similarly be customized by adding a file at ``custom/images/archipelago.png``. You can use the image below to give the icons the familiar Windows look, or you can use it as a layout reference to make your own.

<img width="64" height="64" alt="image" src="https://github.com/user-attachments/assets/cfda170d-1224-4bac-911d-c70519e74691" />

#### Fullscreen Images

As of version 0.1.2, the game's background, logo, and gameplay HUD images can be replaced by adding files at ``custom/images/background.png``, ``custom/images/title.png`` and ``custom/images/hud.png`` respectively. These images take up the full screen area, so it is recommended to import images with the same size as the game window, 900x600 pixels.

## Music
Galaxy Gauntlet does not come with its own music. However, it does support loading custom MP3** files from the folders in ``custom/music``. The game will randomly select a file to play, and then automatically play another random file once that file is completed. The different subfolders indicate which screens will play the contained music files:

 - ``game`` - Files in this folder will only be played when the player is in a level. The selected song will loop until the player leaves the level.
 - ``level_select`` - Files in this folder will only be played when the player is on the level select screen.
 - ``menu`` - Files in this folder will only be played when the player is on the title menu or other menu screens.
 - Music files in the root ``custom/music`` folder are added to all three music pools.

## Sound Effects
Similar to music, Galaxy Gauntlet does not have its own sound effects, but it can load MP3** files. Custom sound effect files can be put in the ``custom/audio`` folder. Sound effects can be designated by the file name's prefix, and multiple files can exist in the folder that share the same prefix; in which case Galaxy Gauntlet will randomly pick one to play when needed. 

A wide variety of events can play sound effects. These events and their related prefixes are listed in the table below. If an event has multiple prefixes, they are listed in order of precedence.

<details>
<summary><b>Sound Effect Table</b></summary>

| Event | File name prefixes |
| --- | --- |
| Red bomb explodes | ``ENTITY064``, ``BOOM`` |
| Player dies to Red Bomb | ``ENTITY064``, ``BOOM``, ``BUMMER`` |
| Ball changes direction | ``BOUNCE`` |
| Player dies | ``BUMMER`` |
| Player dies to fire | ``BURN``, ``BUMMER`` |
| Button is pressed | ``BUTTON`` |
| Chip item is collected | ``ENTITY[ID]``†,  ``CHIP``, ``ITEM``, ``GET`` |
| Creature is cloned from cloning machine | ``CLONE`` |
| Player steps on dirt | ``DIRT`` |
| General door events (key door unlocked, revolving walls) | ``DOOR`` |
| Player completes the level | ``WIN``, ``EXIT`` |
| Player steps on fire with fire boots | ``FIRE`` |
| Player collects an item | ``ENTITY[ID]``†, ``ITEM``, ``GET`` |
| Player dies to a creature | ``ENTITY[ID]``†, ``BUMMER`` |
| Player steps on ice with ice skates | ``ICE`` |
| A key door is unlocked | ``KEY_DOOR``, ``DOOR`` |
| A recessed wall tile turns into a wall | ``NEWWALL`` |
| Player pushes a dirt block | ``PUSH`` |
| Creature is slipping on ice | ``SLIDE`` |
| Player opens the socket door | ``SOCKET``, ``KEY_DOOR``, ``DOOR`` |
| Player dies to water | ``SPLASH``, ``BUMMER`` |
| Creature dies to water | ``SPLASH`` |
| Creature travels through a blue teleporter | ``BLUE_TELEPORT``, ``TELEPORT`` |
| Player loses items to a thief | ``THIEF`` |
| Player walks into an immovable wall | ``WALL`` |
| Player walks into a creature while wearing a helmet | ``WALL`` |
| Player walks on a water tile with flippers | ``WATER`` |

† This prefix is dynamic, depending on the creature or item the player is interacting with. [ID] represents the decimal (base 10) C2M tile specification value for the creature or item, written to three digits with leading zeroes as necessary.

<sup>what?</sup>
<br />
Take the Red Bomb sound effects at the top of the table as an example of a dynamic prefix. Red Bombs are saved in C2M files as the hexadecimal value 0x40, which is equal to the number 64. Because this is not three digits long, put a 0 in front, making it 064, resulting in the prefix ``ENTITY064``. A complete list of C2M tile specifications can be found [here](https://wiki.bitbusters.club/C2M#Tile_specification) under the **Value** column.

</details>

## Remarks
**The Chip's Challenge sprite sheet does not have transparency, which would make a majority of the map look green if it were imported directly into Galaxy Gauntlet. Remove this green background in an image editor to make the sprites appear correctly. It is a goal in a future version of Galaxy Gauntlet to handle this issue automatically.*

***There is limited support for loading WAV files, but only under specific conditions. Because of this, there is no guarantee that these files will be played correctly. It is a goal in a future version of Galaxy Gauntlet to fully support WAV files.*
