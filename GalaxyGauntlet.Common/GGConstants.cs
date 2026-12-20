using System.Runtime.CompilerServices;

namespace GalaxyGauntlet.Common
{
    public enum GameMode
    {
        /// <summary>
        /// Standard gameplay mode, sequentially playing through every level in the directory.
        /// </summary>
        Campaign,

        /// <summary>
        /// Playing a selected level.
        /// </summary>
        QuickPlay,

        /// <summary>
        /// Playing in Archipelago mode.
        /// </summary>
        Archipelago
    }

    public static class GGConstants
    {
        public static string GameName = "Galaxy Gauntlet";

        public static VersionNumber GameVersion = new("0.1.3");

        public static VersionNumber APWorldVersion = new("0.1.3");


        public static class AudioBuses
        {
            public const string Master = nameof(Master);
            public const string Music = nameof(Music);
            public const string SoundEffects = "Sound Effects";
        }


        public static class HelpText
        {
            public static readonly string ArchipelagoSettingsCancelButton = "Returns to the Archipelago menu.";

            public static readonly string ArchipelagoSettingsCreateYAMLButton = "Generates a YAML settings file from the given settings.";

            public static readonly string ArchipelagoSettingsOutputButton = "Opens the folder containing the generated YAML files.";

            public static readonly string ArchipelagoEditSaveButton = "Saves your changes to the Archipelago server.";

            public static readonly string ArchipelagoEditBackButton = "Returns to the Level Select screen without saving changes.";

            public static readonly string SlotName = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Slot Name[/color][/b]",
                string.Empty,
                "Sets the player name for the Archipelago game."
            ]);

            public static readonly string GameName = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Game Name[/color][/b]",
                string.Empty,
                "Sets the name of the Archipelago game."
            ]);

            public static readonly string ScoreGoal = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Score Goal[/color][/b]",
                string.Empty,
                "Sets the minimum score needed to release the game. To disable the score goal, set this value to 0."
            ]);

            public static readonly string LevelCompletionGoal = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Level Completion Goal[/color][/b]",
                string.Empty,
                "Sets the number of levels to complete before the game can be released. To disable the level goal, set this value to 0."
            ]);

            public static readonly string AddAlphabetItems = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Add Alphabet Items[/color][/b]",
                string.Empty,
                "Enables Alphabet Randomizer, which hides individual letters from the screen until they are collected as Archipelago items.",
                "Alphabet items can be added without setting an Alphabet Goal."
            ]);

            public static readonly string AccessibleMenus = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Accessible Alphabet Randomizer Menus[/color][/b]",
                string.Empty,
                "If enabled, letters in menus or functional buttons will always be displayed. Enjoy Alphabet Rando without blank menus!"
            ]);

            public static readonly string AlphabetGoal = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Alphabet Goal[/color][/b]",
                string.Empty,
                "Sets the goal phrase for Alphabet Randomizer. The goal is reached when the needed letter items are received.",
                "If this goal is set, Add Alphabet Items will be enabled."
            ]);

            public static readonly string ChipLocationsPerLevel = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Maximum Chip Locations per Level[/color][/b]",
                string.Empty,
                "Sets the most amount of chips in any level that can be a location in Archipelago. To disable chips from becoming locations, set this value to 0."
            ]);

            public static readonly string ChipLocationDisplay = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Chip Location Display[/color][/b]",
                string.Empty,
                "Sets how chip locations should appear in game. Chips that are not Archipelago locations always appear as regular chips.",
                string.Empty,
                "[b]True[/b] - The icon for uncollected locations will appear according to the item's type.",
                "[b]Vague[/b] - All uncollected locations will appear as a Helpful item.",
                "[b]Hidden[/b] - All chips display as regular chips."
            ]);

            public static readonly string PlayerSprite = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Player Sprite[/color][/b]",
                string.Empty,
                "Sets the sprite to use for the player character. This is a cosmetic setting and does not affect gameplay."
            ]);

            public static readonly string PropFillerAsItems = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Proportion of Filler as Items[/color][/b]",
                string.Empty,
                "Sets the percentage of filler items to be used for helpful items."
            ]);

            public static readonly string PropFillerAsTraps = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Proportion of Filler as Traps[/color][/b]",
                string.Empty,
                "After helpful items are set, this value sets the percentage of remaining filler items to be used for trap items."
            ]);

            public static readonly string DeathlinkSendProb = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Death Link Send Probability[/color][/b]",
                string.Empty,
                "Sets the odds out of 100 that a death will send a death link message to the Archipelago server.",
                string.Empty,
                " - To disable traditional death link, set both this value and [color=\"deep_sky_blue\"]Death Link Receive Probability[/color] to 0.",
                " - To enable traditional death link, set both this value and [color=\"deep_sky_blue\"]Death Link Receive Probability[/color] to 100."
            ]);

            public static readonly string DeathlinkReceiveProb = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Death Link Receive Probability[/color][/b]",
                string.Empty,
                "Sets the odds out of 100 that a death from another player will result in a death.",
                string.Empty,
                " - To disable traditional death link, set both this value and [color=\"deep_sky_blue\"]Death Link Send Probability[/color] to 0.",
                " - To enable traditional death link, set both this value and [color=\"deep_sky_blue\"]Death Link Send Probability[/color] to 100."
            ]);

            public static readonly string CruelTimeItems = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Enable Cruel Time Items[/color][/b]",
                string.Empty,
                "If enabled, Time Bonus and Time Penalty items will affect the timer on levels without a time limit."
            ]);


            public static readonly string ShuffleEnemySprites = string.Join("\r\n", [
                "[b][color=\"deep_sky_blue\"]Shuffle Enemy Sprites[/color][/b]",
                string.Empty,
                "If enabled, enemies will be disguised as other enemies. This is visual only and does not affect the enemy's behavior."
            ]);
        }


        public static class MenuIndexes
        {
            public const int TitleOrPauseMenu = 0;
            public const int SettingsMenu = 1;
            public const int ArchipelagoMenu = 2;
        }


        public static class SoundEffects
        {
            public const string Beep = "BEEP";
            public const string Bloop = "BLOOP";

            /// <summary>
            /// Played when a bomb explodes
            /// </summary>
            public const string Boom = "BOOM";

            /// <summary>
            /// Played when a ball reverses direction.
            /// </summary>
            public const string Bounce = "BOUNCE";

            /// <summary>
            /// Played as the generic player death noise.
            /// </summary>
            public const string Bummer = "BUMMER";

            /// <summary>
            /// Played when a player dies to fire.
            /// </summary>
            public const string Burn = "BURN";

            /// <summary>
            /// Played when a button is pressed.
            /// </summary>
            public const string ButtonPressed = "BUTTON";

            /// <summary>
            /// Played when a chip item is collected. Takes precedence
            /// over ITEM and GET sound effects.
            /// </summary>
            public const string Chip = "CHIP";

            /// <summary>
            /// Played when an entity is cloned from a cloning machine.
            /// </summary>
            public const string Clone = "CLONE";

            /// <summary>
            /// Played when a dirt tile is stepped on.
            /// </summary>
            public const string Dirt = "DIRT";

            /// <summary>
            /// Played when a key door is unlocked.
            /// </summary>
            public const string Door = "DOOR";

            /// <summary>
            /// Played when the player reaches the exit tile.
            /// </summary>
            public const string Exit = "EXIT";

            /// <summary>
            /// Played when the player is walking on fire tiles with 
            /// fire boots on.
            /// </summary>
            public const string Fire = "FIRE";

            /// <summary>
            /// Played when an item is collected.
            /// </summary>
            public const string Get = "GET";

            /// <summary>
            /// Played when the player is walking on ice with ice 
            /// skates on.
            /// </summary>
            public const string Ice = "ICE";

            /// <summary>
            /// Played when an item is collected. Takes precedence
            /// over GET sound effects.
            /// </summary>
            public const string Item = "ITEM";

            /// <summary>
            /// Played when a player opens a key door.
            /// </summary>
            public const string KeyDoor = "KEY_DOOR";

            /// <summary>
            /// Played when a recessed wall tile transforms into a wall.
            /// </summary>
            public const string NewWall = "NEWWALL";

            /// <summary>
            /// Played when the player dies from running out of time.
            /// </summary>
            public const string OutOfTime = "OUT_OF_TIME";

            /// <summary>
            /// Played when a player pushes a dirt block.
            /// </summary>
            public const string Push = "PUSH";

            /// <summary>
            /// Played when a creature is slipping on ice.
            /// </summary>
            public const string Slide = "SLIDE";

            /// <summary>
            /// Played when the player opens the socket door.
            /// </summary>
            public const string Socket = "SOCKET";

            /// <summary>
            /// Played when a creature dies to water.
            /// </summary>
            public const string Splash = "SPLASH";

            /// <summary>
            /// Played when a creature goes through a blue teleporter.
            /// Takes precedence over TELEPORT sound effects.
            /// </summary>
            public const string BlueTeleporter = "BLUE_TELEPORT";

            /// <summary>
            /// Played when a creature goes through a red teleporter.
            /// Takes precedence over TELEPORT sound effects.
            /// </summary>
            public const string RedTeleporter = "RED_TELEPORT";

            /// <summary>
            /// Played when a creature goes through a green teleporter.
            /// Takes precedence over TELEPORT sound effects.
            /// </summary>
            public const string GreenTeleporter = "GREEN_TELEPORT";

            /// <summary>
            /// Played when a creature goes through a yellow teleporter.
            /// Takes precedence over TELEPORT sound effects.
            /// </summary>
            public const string YellowTeleporter = "YELLOW_TELEPORT";

            /// <summary>
            /// Played when a creature goes through a teleporter.
            /// </summary>
            public const string Teleporter = "TELEPORT";

            /// <summary>
            /// Played when a player loses items to a thief.
            /// </summary>
            public const string Thief = "THIEF";

            /// <summary>
            /// Played when a player walks into an immovable wall.
            /// </summary>
            public const string Wall = "WALL";

            /// <summary>
            /// Played when a player walks on a water tile with flippers on.
            /// </summary>
            public const string Water = "WATER";

            /// <summary>
            /// Played when the player reaches the exit tile.
            /// Takes precedence over EXIT sound effects.
            /// </summary>
            public const string Win = "WIN";


            public static string EntitySoundEffectPrefix(int entityId)
            {
                return $"ENTITY{entityId:000}";
            }
        }


        public static class ScenePaths
        {
            public const string GameplayScreen = "res://screens/GameplayScreen/GameplayScreen.tscn";
            public const string LevelSelect = "res://screens/LevelSelect/LevelSelect.tscn";
            public const string SettingsMenu = "res://screens/SettingsMenu/SettingsMenu.tscn";
            public const string TitleScreen = "res://screens/TitleScreen/TitleScreen.tscn";
        }


        public static class SaveSlotNames
        {
            public const string Autosave = "autosave";
            public const string Archipelago = "archipelago";
        }


        public static class Settings
        {
            public const string GameConfigFilePath = "user://gamedata.config";

            public const string GameDataConfigSection = "GameData";

            public const string MasterVolume = nameof(MasterVolume);
            
            public const string MusicVolume = nameof(MusicVolume);

            public const string SoundEffectsVolume = nameof(SoundEffectsVolume);

            public const string WindowMagnifier = nameof(WindowMagnifier);

            public const string ArchipelagoGameName = nameof(ArchipelagoGameName);

            public const string ArchipelagoServer = nameof(ArchipelagoServer);

            public const string ArchipelagoPort = nameof(ArchipelagoPort);

            public const string ArchipelagoSlotName = nameof(ArchipelagoSlotName);

            public const string ArchipelagoPassword = nameof(ArchipelagoPassword);
        }


        public static class Archipelago
        {
            public static class DataStorageKeys
            {
                public const string SaveData = "save_data";
            }


            public static class SlotDataKeys
            {
                public const string PlayerSprite = "player_sprite";
                public const string LevelHash = "level_hash";
                public const string DeathLinkSendProbability = "death_link_send_probability";
                public const string DeathLinkReceiveProbability = "death_link_receive_probability";
                public const string ScoreGoal = "score_goal";
                public const string LevelCompletionGoal = "level_completion_goal";
                public const string TotalLevelCount = "total_level_count";
                public const string APWorldVersion = "ap_world_version";
                public const string IgnoreLevelFiles = "ignore_level_files";
                public const string CruelTimeItems = "cruel_time_items";
                public const string ChipLocationDisplay = "chip_location_display";
                public const string MaximumChipLocationsPerLevel = "maximum_chip_locations_per_level";
                public const string ShuffleEnemySprites = "shuffle_enemy_sprites";
                public const string AddAlphabetItems = "add_alphabet_items";
                public const string AlphabetGoal = "alphabet_goal";
                public const string AccessibleAlphabetRando = "accessible_alphabet_rando";
            }


            public static class ItemNames
            {
                public const string SingleUseRedKey = "Single-Use Red Key";
                public const string SingleUseBlueKey = "Single-Use Blue Key";
                public const string SingleUseYellowKey = "Single-Use Yellow Key";
                public const string SingleUseGreenKey = "Single-Use Green Key";
                public const string SingleUseIceSkates = "Single-Use Ice Skates";
                public const string SingleUseFireBoots = "Single-Use Fire Boots";
                public const string SingleUseSuctionBoots = "Single-Use Suction Boots";
                public const string SingleUseFlippers = "Single-Use Flippers";
                public const string SingleUseHelmet = "Single-Use Helmet";
                public const string SingleUseSecretEye = "Single-Use Secret Eye";
                public const string TimeBonus = "Time Bonus";
                public const string BigMap = "Big Map";
                public const string Filler = "Filler";
            }


            public static class TrapNames {
                public const string TimePenalty = "Time Penalty";
                public const string Teeth = "Teeth";
                public const string Walker = "Walker";
                public const string Blob = "Blob";
                public const string Confusion = "Confusion";
                public const string SmallMap = "Small Map";
                public const string Dispatch = "Dispatch";
            }


            public static readonly string[] DispatchMessages = [
                "Dear Chip, In order to outsmart the spies, I built a secret wall panel, but I can't remember where I put it. I also added a lot of anti-spy bombs. If you come across any, detonate them with blocks. Blocks are also great for holding open bear traps. Sincerely, Melinda."
                , "Dear Chip, This level reminds me of my elementary school days when I experienced the burning fires of passion to learn, the keys to wisdom, and the bombs and bear traps of my first social encounters. Just remember that blocks come through again in the end. Reminiscently, Melinda."
                , "Dear Chip, Sorry about all the green blobs. They came from a genetics experiment that didn't quite go right. I walled off this lab quite some time ago, and wouldn't dream of asking you to go in, except that I left 88 chips there. This level requires patience, good timing, patience, and patience. Patiently, Melinda."
                , "Dear Chip, I stutter with excitement when I think of the 170 chips I left in this area! Timing is important. You'll no doubt run across, or be run over by, my pet paramecium. He's been all alone in the lab for too long. You'll have to move fast to snatch the last chip away from him. I expect you might be trampled a few times, but believe me, Chip, it can be done! Apologetically, Melinda"
                , "Dear Chip, In some ways this will be the most important level for you. So, cypher, Chip, cypher! Secretly, Melinda."
                , "Dear Chip, If only we lived in a more perfect world. The bad news is I posted 12 terrible monsters here to guard my chips from spies! But the good news is you only have to make one of them chase you. My advice: Be ready to run and know where you're running to. I hope the monsters don't kill you too many times. Hopefully Yours, Melinda"
                , "Dear Chip, This level will seem more fair if you take the time to read the hint. This is a level that could become Totally Fair! In the meantime, Chip, it's important for you to know that when you get caught in those bear traps, it causes me pain, too! Commiseratingly Yours, Melinda"
                , "Dear Chip, Yes, I returned to my genetic engineering even after having sworn it off. Once again things have gotten out of control. I wouldn't ask anyone but you, Chip, to go in there. There is no time limit for this level, so learn from your mistakes and have patience and perseverance. Loyally, Melinda."
                , "Dear Chip, This level is so high that it officially doesn't exist, so I can't even tell you its number. But, toward the very end of your journey you might come upon my Force Field laboratory. Slide around and get a feel for how to best get to where you want to go. You'll have to be quick when you transfer from one force field direction to another, but remember there is no time limit. Forcefully, Melinda."
            ];


            public static class PlayerSpriteIndexes
            {
                public const int Chip = 0;
                public const int Teeth = 1;
                public const int BlueTank = 2;
                public const int Glider = 3;
                public const int Bug = 4;
                public const int Paramecium = 5;
                public const int Fireball = 6;
                public const int Walker = 7;
            }


            public static class ChipLocationDisplayIndexes
            {
                public const int True = 0;
                public const int Vague = 1;
                public const int Hidden = 2;
            }
        }


        public static class ByteCodes
        {
            public static class Entities
            {
                public const int None = 0x00;
                public const int Floor = 0x01;
                public const int Wall = 0x02;
                public const int IceTile = 0x03;
                public const int Ice_SW = 0x04;
                public const int Ice_NW = 0x05;
                public const int Ice_NE = 0x06;
                public const int Ice_SE = 0x07;
                public const int Water = 0x08;
                public const int Fire = 0x09;
                public const int ForceFloor_N = 0x0A;
                public const int ForceFloor_E = 0x0B;
                public const int ForceFloor_S = 0x0C;
                public const int ForceFloor_W = 0x0D;
                public const int GreenToggleWall = 0x0E;
                public const int GreenToggleFloor = 0x0F;
                public const int RedTeleporter = 0x10;
                public const int BlueTeleporter = 0x11;
                public const int YellowTeleporter = 0x12;
                public const int GreenTeleporter = 0x13;
                public const int Exit = 0x14;
                public const int Slime = 0x15;
                public const int Player = 0x16;
                public const int DirtBlock = 0x17;
                public const int Walker = 0x18;
                public const int Glider = 0x19;
                public const int IceBlock = 0x1A;
                public const int ThinWall_S = 0x1B;
                public const int ThinWall_E = 0x1C;
                public const int ThinWall_SE = 0x1D;
                public const int Gravel = 0x1E;
                public const int GreenButton = 0x1F;
                public const int BlueButton = 0x20;
                public const int BlueTank = 0x21;
                public const int RedDoor = 0x22;
                public const int BlueDoor = 0x23;
                public const int YellowDoor = 0x24;
                public const int GreenDoor = 0x25;
                public const int RedKey = 0x26;
                public const int BlueKey = 0x27;
                public const int YellowKey = 0x28;
                public const int GreenKey = 0x29;
                public const int Chip = 0x2A;
                public const int ExtraChip = 0x2B;
                public const int Socket = 0x2C;
                public const int RecessedWall = 0x2D;
                public const int HiddenWall = 0x2E;
                public const int InvisibleWall = 0x2F;
                public const int BlueWall = 0x30;
                public const int FakeBlueWall = 0x31;
                public const int Dirt = 0x32;
                public const int Bug = 0x33;
                public const int Paramecium = 0x34;
                public const int Ball = 0x35;
                public const int Blob = 0x36;
                public const int Teeth = 0x37;
                public const int Fireball = 0x38;
                public const int RedButton = 0x39;
                public const int BrownButton = 0x3A;
                public const int IceSkates = 0x3B;
                public const int SuctionBoots = 0x3C;
                public const int FireBoots = 0x3D;
                public const int Flippers = 0x3E;
                public const int ToolThief = 0x3F;
                public const int RedBomb = 0x40;
                public const int TrapInactive = 0x41;
                public const int TrapActive = 0x42;
                public const int CloneMachine_V1 = 0x43;
                public const int CloneMachine = 0x44;
                public const int HintPanel = 0x45;
                public const int ForceFloor_R = 0x46;
                public const int GrayButton = 0x47;
                public const int SwivelDoor_SW = 0x48;
                public const int SwivelDoor_NW = 0x49;
                public const int SwivelDoor_NE = 0x4A;
                public const int SwivelDoor_SE = 0x4B;
                public const int TimeBonus = 0x4C;
                public const int Stopwatch = 0x4D;
                public const int Transmogrifier = 0x4E;
                public const int RailroadTrack = 0x4F;
                public const int SteelWall = 0x50;
                public const int TimeBomb = 0x51;
                public const int Helmet = 0x52;
                public const int Melinda = 0x56;
                public const int TimidTeeth = 0x57;
                public const int Explosion = 0x58;
                public const int HikingBoots = 0x59;
                public const int MaleOnlySign = 0x5A;
                public const int FemaleOnlySign = 0x5B;
                public const int LogicGate = 0x5C;
                public const int PinkButton = 0x5E;
                public const int FlameJet_Off = 0x5F;
                public const int FlameJet_On = 0x60;
                public const int OrangeButton = 0x61;
                public const int LightningBolt = 0x62;
                public const int YellowTank = 0x63;
                public const int YellowTankButton = 0x64;
                public const int MirrorPlayer = 0x65;
                public const int MirrorMelinda = 0x66;
                public const int BowlingBall = 0x68;
                public const int Rover = 0x69;
                public const int TimePenalty = 0x6A;
                public const int CustomFloor = 0x6B;
                public const int ThinWallOrCanopy = 0x6D;
                public const int RailroadSign = 0x6F;
                public const int CustomWall = 0x70;
                public const int LetterTile = 0x71;
                public const int PurpleToggleFloor = 0x72;
                public const int PurpleToggleWall = 0x73;
                public const int Modifier_8Bit = 0x76;
                public const int Modifier_16Bit = 0x77;
                public const int Modifier_32Bit = 0x78;
                public const int PointFlag10 = 0x7A;
                public const int PointFlag100 = 0x7B;
                public const int PointFlag1000 = 0x7C;
                public const int GreenWall = 0x7D;
                public const int FakeGreenWall = 0x7E;
                public const int NotAllowedSign = 0x7F;
                public const int PointFlag2X = 0x80;
                public const int DirecitonalBlock = 0x81;
                public const int FloorMimic = 0x82;
                public const int GreenBomb = 0x83;
                public const int GreenChip = 0x84;
                public const int BlackButton = 0x87;
                public const int OnOffSwitch_Off = 0x88;
                public const int OnOffSwitch_On = 0x89;
                public const int KeyThief = 0x8A;
                public const int Ghost = 0x8B;
                public const int SteelFoil = 0x8C;
                public const int Turtle = 0x8D;
                public const int SecretEye = 0x8E;
                public const int Bribe = 0x8F;
                public const int SpeedBoots = 0x90;
                public const int Hook = 0x92;
            }


            public static class OrientationBytes
            {
                public const int North = 0x00;
                public const int East = 0x01;
                public const int South = 0x02;
                public const int West = 0x03;
            }


            public static class ThinWallBits
            {
                public const int North = 0x01;
                public const int East = 0x02;
                public const int South = 0x04;
                public const int West = 0x08;
                public const int Canopy = 0x10;
            }
        }


        public static class ZIndexes
        {
            public const int Tile = 0;
            public const int Item = 6;
            public const int Player = 9;
            public const int Creature = 10;
            public const int Canopy = 20;
            public const int DialogWindow = 100;
        }


        public static class SpriteFrameIndexes
        {
            public const int RedDoor = 16;
            public const int BlueDoor = 17;
            public const int YellowDoor = 18;
            public const int GreenDoor = 19;
            public const int RedKey = 20;
            public const int BlueKey = 21;
            public const int YellowKey = 22;
            public const int GreenKey = 23;
            public const int DirtBlock = 24;
            public const int DirtBlock_XRay = 25;
            public const int Ice = 26;
            public const int Ice_SE = 27;
            public const int Ice_SW = 28;
            public const int Ice_NE = 29;
            public const int Ice_NW = 30;
            public const int CloneMachine = 31;
            public const int Floor = 32;
            public const int Wall = 33;
            public const int LetterPanel = 34;
            public const int ToolThief = 35;
            public const int Socket = 36;
            public const int HintPanel = 37;
            public const int Exit = 38;
            public const int IceBlock = 42;
            public const int IceBlock_XRay = 43;
            public const int GreenChip = 57;
            public const int ExtraChip = 58;
            public const int Chip = 59;
            public const int Bribe = 60;
            public const int Canopy = 62;
            public const int Canopy_XRay = 63;
            public const int RedBomb = 69;
            public const int GreenBomb = 70;
            public const int NoSprite = 71;
            public const int Flippers = 96;
            public const int FireBoots = 97;
            public const int IceSkates = 98;
            public const int SuctionBoots = 99;
            public const int BlueButton = 104;
            public const int GreenButton = 105;
            public const int RedButton = 106;
            public const int BrownButton = 107;
            public const int Bug_N = 112;
            public const int Bug_E = 116;
            public const int Bug_S = 120;
            public const int Bug_W = 124;
            public const int BlueTank_N = 128;
            public const int BlueTank_E = 130;
            public const int BlueTank_S = 132;
            public const int BlueTank_W = 134;
            public const int Glider_N = 136;
            public const int Glider_E = 138;
            public const int Glider_S = 140;
            public const int Glider_W = 142;
            public const int GreenToggleFloor = 144;
            public const int ToggleWall = 152;
            public const int TrapActive = 153;
            public const int TrapInactive = 154;
            public const int GrayButton = 155;
            public const int Fireball_N = 156;
            public const int Fireball_E = 157;
            public const int Fireball_S = 158;
            public const int Fireball_W = 159;
            public const int BlueWall = 160;
            public const int BlueTeleporter = 164;
            public const int RecessedWall = 168;
            public const int Gravel = 169;
            public const int Ball = 170;
            public const int Teeth_N = 176;
            public const int Teeth_E = 179;
            public const int Teeth_W = 182;
            public const int SwivelDoor_SW = 185;
            public const int SwivelDoor_NW = 186;
            public const int SwivelDoor_NE = 187;
            public const int SwivelDoor_SE = 188;
            public const int TimePenalty = 191;
            public const int Paramecium_N = 192;
            public const int Paramecium_E = 195;
            public const int Paramecium_S = 198;
            public const int Paramecium_W = 201;
            public const int Walker = 208;
            public const int Helmet = 224;
            public const int TimeToggle = 238;
            public const int TimeBonus = 239;
            public const int Blob = 240;
            public const int DebugSprite = 256;
            public const int SecretEye = 299;
            public const int ForceFloor_N = 304;
            public const int ForceFloor_S = 305;
            public const int ForceFloor_E = 306;
            public const int GreenTeleporter = 308;
            public const int YellowTeleporter = 309;
            public const int Transmogrifier = 316;
            public const int ForceFloor_W = 322;
            public const int RedTeleporter = 324;
            public const int Slime = 328;
            public const int ForceFloor_R = 336;
            public const int Player_N = 392;
            public const int Player_E = 393;
            public const int Player_S = 394;
            public const int Player_W = 395;
            public const int Water = 396;
            public const int Fire = 476;
            public const int Dirt = 500;
        }


        public static class ThinWallSpriteFrameIndexes
        {
            public const int North_West = 0;
            public const int North_East = 1;
            public const int East_North = 2;
            public const int East_South = 3;
            public const int South_West = 4;
            public const int South_East = 5;
            public const int West_North = 6;
            public const int West_South = 7;
        }


        public static class ArchipelagoItemSpriteIndexes
        {
            public const int Useful = 0;
            public const int Progression = 1;
            public const int Filler = 2;
            public const int Trap = 3;
        }


        public static class DeathMessages
        {
            public static string ArchipelagoDisconnect = "Ooops! The connection to Archipelago was lost!";

            public static string MovingBlocks = "Ooops! Watch out for moving blocks!";

            public static string OutOfTime = "Ooops! Out of time!";

            public static string Monsters = "Ooops! Look out for creatures!";

            public static string Bombs = "Ooops! Don't touch the bombs!";

            public static string Fire = "Ooops! Don't step in the fire without fire boots!";

            public static string Water = "Ooops! You can't swim without flippers!";

            public static string Slime = "Ooops! Watch out for slime!";
        }
    }
}
