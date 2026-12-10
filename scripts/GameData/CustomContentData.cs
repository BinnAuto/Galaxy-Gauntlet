using System.Collections.Generic;
using System.Linq;

namespace GalaxyGauntlet.scripts
{
    public static partial class GameData
    {
        public static CustomContentData CustomContent = new();
    }

    public class CustomContentData
    {
        public SpriteFrames SpriteFrames;

        public SpriteFrames ArchipelagoSpriteFrames;

        public Texture2D BackgroundTexture;

        public Texture2D TitleTexture;

        public Texture2D HudTexture;

        public Godot.Color? TileTransparentColor;

        public Dictionary<string, List<AudioStream>> MusicStreams = [];

        public Dictionary<string, List<AudioStream>> SoundEffects = [];

        private const string CustomRootFolder = "./custom";

        private const string AudioFolder = $"{CustomRootFolder}/audio";

        private const string CustomImagesFolder = $"{CustomRootFolder}/images";

        private const string MusicRootFolder = $"{CustomRootFolder}/music";

        private const string MenuMusicFolder = "menu";

        private const string GameMusicFolder = "game";

        private const string LevelSelectMusicFolder = "level_select";

        private readonly string[] AudioFileExtensions = [".mp3"]; //, ".wav", ".ogg"];

        public CustomContentData()
        {
            BuildContentDirectories();
            ReloadCustomContent();
        }


        public void ReloadCustomContent()
        {
            MusicStreams.Clear();
            SoundEffects.Clear();
            LoadSpriteFrames();
            LoadImages();
            LoadMusicFiles();
            LoadSoundEffects();
        }


        public AudioStream GetRandomSoundEffect()
        {
            List<AudioStream> audioStreams = [];
            foreach(var kvp in SoundEffects)
            {
                audioStreams.AddRange(kvp.Value);
            }
            if(audioStreams.Count == 0)
            {
                return null;
            }

            RandomNumberGenerator rng = new();
            int selectedIndex = rng.RandiRange(0, audioStreams.Count - 1);
            return audioStreams[selectedIndex];
        }


        public AudioStream GetMusicAudioStream(string folderName)
        {
            GGLogger.DebugLogToFile($"Getting music stream from folder {folderName}...");
            if(false == MusicStreams.ContainsKey(folderName))
            {
                GGLogger.DebugLogToFile("No streams found from that folder.");
                return null;
            }

            RandomNumberGenerator rng = new();
            int selectedIndex = rng.RandiRange(0, MusicStreams[folderName].Count - 1);
            return MusicStreams[folderName][selectedIndex];
        }


        public AudioStream GetSoundEffect(params string[] filePrefixes)
        {
            GGLogger.DebugLogToAll($"Getting sound effect from {string.Join(",", filePrefixes)}");
            foreach(string prefix in filePrefixes)
            {
                if(false == SoundEffects.ContainsKey(prefix))
                {
                    continue;
                }

                var soundEffects = SoundEffects[prefix];
                if(soundEffects.Count == 1)
                {
                    return soundEffects[0];
                }

                RandomNumberGenerator rng = new();
                int selectedIndex = rng.RandiRange(0, soundEffects.Count - 1);
                return soundEffects[selectedIndex];
            }

            return null;
        }


        private static void BuildContentDirectories()
        {
            GGLogger.DebugLogToFile("Building custom content directories...");
            Directory.CreateDirectory(CustomRootFolder);
            Directory.CreateDirectory(MusicRootFolder);
            Directory.CreateDirectory($"{MusicRootFolder}/{MenuMusicFolder}");
            Directory.CreateDirectory($"{MusicRootFolder}/{LevelSelectMusicFolder}");
            Directory.CreateDirectory($"{MusicRootFolder}/{GameMusicFolder}");
            Directory.CreateDirectory(AudioFolder);
            Directory.CreateDirectory(CustomImagesFolder);
            GGLogger.DebugLogToFile("Successfully created custon content directories.");
        }



        private void LoadSpriteFrames()
        {
            try
            {
                GGLogger.DebugLogToFile("Loading sprite frames");

                #region Loading Tile Sprites

                SpriteFrames spriteFrames = (SpriteFrames)GD.Load("res://sprite_frames/tile_sprites.tres");
                string customSpritePath = $"{CustomImagesFolder}/sprites.png";
                if (File.Exists(customSpritePath))
                {
                    try
                    {
                        GGLogger.DebugLogToFile($"Custom tile sprite sheet found at {customSpritePath}.");
                        Vector2I minDimensions = new(512, 1024);
                        var image = Image.LoadFromFile(customSpritePath);
                        TileTransparentColor = image.GetPixel(0, 0); // TODO: Use shader to convert nontransparent color to transparent.
                        if (image.GetWidth() < minDimensions.X
                            || image.GetHeight() < minDimensions.Y)
                        {
                            throw new($"The custom sprite sheet is too small. It must be at least {minDimensions.X} pixels wide and {minDimensions.Y} pixels high.");
                        }

                        var spriteSheet = ImageTexture.CreateFromImage(image);
                        spriteFrames = new();

                        #region Build default tile animation frames

                        GGLogger.DebugLogToFile("Building animation \"default\"...");
                        if (false == spriteFrames.HasAnimation("default"))
                        {
                            spriteFrames.AddAnimation("default");
                        }
                        spriteFrames.SetAnimationSpeed("default", 0);
                        spriteFrames.SetAnimationLoop("default", false);
                        for (int y = 0; y < 32; y++)
                        {
                            for (int x = 0; x < 16; x++)
                            {
                                AtlasTexture atlas = new()
                                {
                                    Atlas = spriteSheet,
                                    Region = new(32 * x, 32 * y, 32, 32)
                                };
                                spriteFrames.AddFrame("default", atlas);
                            }
                        }

                        #endregion

                        #region Build Thin Wall animation frames

                        GGLogger.DebugLogToFile("Building animation \"thin_wall\"...");
                        if (false == spriteFrames.HasAnimation("thin_wall"))
                        {
                            spriteFrames.AddAnimation("thin_wall");
                        }
                        spriteFrames.SetAnimationSpeed("thin_wall", 0);
                        spriteFrames.SetAnimationLoop("thin_wall", false);
                        Vector2I[] wallCoordinates = [
                            new(32, 320),
                            new(48, 320),
                            new(80, 320),
                            new(80, 336),
                            new(32, 336),
                            new(48, 336),
                            new(64, 320),
                            new(64, 336)
                        ];
                        foreach (var coordinate in wallCoordinates)
                        {
                            AtlasTexture atlas = new()
                            {
                                Atlas = spriteSheet,
                                Region = new(coordinate.X, coordinate.Y, 16, 16)
                            };
                            spriteFrames.AddFrame("thin_wall", atlas);
                        }

                        #endregion

                        #region Build Digit animation frames

                        GGLogger.DebugLogToFile("Building animation \"digits\"...");
                        if(false == spriteFrames.HasAnimation("digits"))
                        {
                            spriteFrames.AddAnimation("digits");
                        }
                        spriteFrames.SetAnimationSpeed("digits", 0);
                        spriteFrames.SetAnimationLoop("digits", false);
                        for(int i = 0; i < 11; i++)
                        {
                            AtlasTexture atlas = new()
                            {
                                Atlas = spriteSheet,
                                Region = new(24 * i, 96, 24, 32)
                            };
                            spriteFrames.AddFrame("digits", atlas);
                        }

                        #endregion

                        #region Build Letter animation frames

                        GGLogger.DebugLogToFile("Building animation \"letters\"...");
                        if (false == spriteFrames.HasAnimation("letters"))
                        {
                            spriteFrames.AddAnimation("letters");
                        }
                        spriteFrames.SetAnimationSpeed("letters", 0);
                        spriteFrames.SetAnimationLoop("letters", false);
                        for (int y = 0; y < 32; y++)
                        {
                            for (int x = 0; x < 2; x++)
                            {
                                AtlasTexture atlas = new()
                                {
                                    Atlas = spriteSheet,
                                    Region = new(16 * x, 16 * y, 16, 16)
                                };
                                spriteFrames.AddFrame("letters", atlas);
                            }
                        }

                        #endregion

                        GGLogger.LogToAll("Successfully loaded custom tile sprite sheet.");
                    }
                    catch (Exception e)
                    {
                        GGLogger.LogException("Error occurred while loading custom tile sprite sheet", e);
                        TileTransparentColor = null;
                        GGLogger.DebugLogToFile("Falling back to default tile sprites");
                        spriteFrames = (SpriteFrames)GD.Load("res://sprite_frames/tile_sprites.tres");
                    }
                }
                SpriteFrames = spriteFrames;

                #endregion

                #region Loading Archipelago Sprites

                SpriteFrames archipelagoFrames = (SpriteFrames)GD.Load("res://sprite_frames/archipelago_tile_sprites.tres");
                string archipelagoSpritePath = $"{CustomImagesFolder}/archipelago.png";
                if (File.Exists(archipelagoSpritePath))
                {
                    try
                    {
                        GGLogger.DebugLogToFile($"Custom archipelago sprite sheet found at {archipelagoSpritePath}.");
                        Vector2I minDimensions = new(64, 64);
                        var image = Image.LoadFromFile(archipelagoSpritePath);
                        if (image.GetWidth() < minDimensions.X
                            || image.GetHeight() < minDimensions.Y)
                        {
                            throw new($"The custom sprite sheet is too small. It must be at least {minDimensions.X} pixels wide and {minDimensions.Y} pixels high.");
                        }

                        var spriteSheet = ImageTexture.CreateFromImage(image);
                        archipelagoFrames = new();

                        GGLogger.DebugLogToFile("Building animation \"default\"");
                        if (false == archipelagoFrames.HasAnimation("default"))
                        {
                            archipelagoFrames.AddAnimation("default");
                        }
                        archipelagoFrames.SetAnimationSpeed("default", 0);
                        archipelagoFrames.SetAnimationLoop("default", false);
                        for (int y = 0; y < 2; y++)
                        {
                            for (int x = 0; x < 2; x++)
                            {
                                AtlasTexture atlas = new()
                                {
                                    Atlas = spriteSheet,
                                    Region = new(32 * x, 32 * y, 32, 32)
                                };
                                archipelagoFrames.AddFrame("default", atlas);
                            }
                        }

                        GGLogger.LogToAll("Successfully loaded custom archipelago sprite sheet.");
                    }
                    catch (Exception e)
                    {
                        GGLogger.LogException("Error occurred while loading custom Archipelago sprite sheet", e);
                        TileTransparentColor = null;
                        GGLogger.DebugLogToFile("Falling back to default archipelago sprites");
                        archipelagoFrames = (SpriteFrames)GD.Load("res://sprite_frames/archipelago_tile_sprites.tres");
                    }
                }
                ArchipelagoSpriteFrames = archipelagoFrames;

                #endregion

                GGLogger.DebugLogToFile("Successfully loaded sprite frames.");
            }
            catch (Exception error)
            {
                GGLogger.LogException("Error occurred while loading sprite frames", error);
            }
        }


        public void LoadImages()
        {
            BackgroundTexture = (Texture2D)GD.Load("res://images/background.png");
            string customBackgroundPath = $"{CustomImagesFolder}/background.png";
            if (File.Exists(customBackgroundPath))
            {
                var backgroundImage = Image.LoadFromFile(customBackgroundPath);
                BackgroundTexture = ImageTexture.CreateFromImage(backgroundImage);
            }

            TitleTexture = (Texture2D)GD.Load("res://images/ui/title.png");
            string customTitlePath = $"{CustomImagesFolder}/title.png";
            if (File.Exists(customTitlePath))
            {
                var titleImage = Image.LoadFromFile(customTitlePath);
                TitleTexture = ImageTexture.CreateFromImage(titleImage);
            }

            HudTexture = (Texture2D)GD.Load("res://images/ui/HUD.png");
            string customHudPath = $"{CustomImagesFolder}/hud.png";
            if(File.Exists(customHudPath))
            {
                var hudImage = Image.LoadFromFile(customHudPath);
                HudTexture = ImageTexture.CreateFromImage(hudImage);
            }
        }


        private void LoadMusicFiles()
        {
            List<string> universalMusicFiles = [];
            List<string> menuMusicFiles = [];
            List<string> levelSelectMusicFiles = [];
            List<string> gameMusicFiles = [];
            foreach(var fileExtension in AudioFileExtensions)
            {
                universalMusicFiles.AddRange(Directory.GetFiles(MusicRootFolder, $"*{fileExtension}"));
                menuMusicFiles.AddRange(Directory.GetFiles($"{MusicRootFolder}/{MenuMusicFolder}", $"*{fileExtension}"));
                levelSelectMusicFiles.AddRange(Directory.GetFiles($"{MusicRootFolder}/{LevelSelectMusicFolder}", $"*{fileExtension}"));
                gameMusicFiles.AddRange(Directory.GetFiles($"{MusicRootFolder}/{GameMusicFolder}", $"*{fileExtension}"));
            }

            List<AudioStream> universalMusicStreams = [];
            foreach(var file in universalMusicFiles)
            {
                var audioStream = BuildAudioStream(file);
                universalMusicStreams.Add(audioStream);
            }
            universalMusicStreams = universalMusicStreams.Where(e => e is not null).ToList();

            List<AudioStream> menuMusicStreams = [];
            foreach (var file in menuMusicFiles)
            {
                var audioStream = BuildAudioStream(file);
                menuMusicStreams.Add(audioStream);
            }
            menuMusicStreams.AddRange(universalMusicStreams);
            menuMusicStreams = menuMusicStreams.Where(e => e is not null).ToList();

            List<AudioStream> levelSelectMusicStreams = [];
            foreach (var file in levelSelectMusicFiles)
            {
                var audioStream = BuildAudioStream(file);
                levelSelectMusicStreams.Add(audioStream);
            }
            levelSelectMusicStreams.AddRange(universalMusicStreams);
            levelSelectMusicStreams = levelSelectMusicStreams.Where(e => e is not null).ToList();

            List<AudioStream> gameMusicStreams = [];
            foreach (var file in gameMusicFiles)
            {
                var audioStream = BuildAudioStream(file);
                gameMusicStreams.Add(audioStream);
            }
            gameMusicStreams.AddRange(universalMusicStreams);
            gameMusicStreams = gameMusicStreams.Where(e => e is not null).ToList();

            MusicStreams = new Dictionary<string, List<AudioStream>> {
                { MenuMusicFolder, menuMusicStreams }
                , { LevelSelectMusicFolder, levelSelectMusicStreams }
                , { GameMusicFolder, gameMusicStreams }
            };
        }


        private void LoadSoundEffects()
        {
            List<string> sfxFiles = [];
            foreach(var fileExtension in AudioFileExtensions)
            {
                sfxFiles.AddRange(Directory.GetFiles(AudioFolder, $"*{fileExtension}"));
            }
            if(sfxFiles.Count == 0)
            {
                return;
            }

            foreach(string file in sfxFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                AudioStream audioStream = BuildAudioStream(file);
                if(audioStream is null)
                {
                    continue;
                }

                if(fileName.StartsWith(GGConstants.SoundEffects.Beep, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Beep, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Bloop, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Beep, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Boom, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Boom, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Bounce, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Bounce, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Bummer, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Bummer, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Burn, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Burn, audioStream);
                    continue;
                }
                else if(fileName.StartsWith(GGConstants.SoundEffects.ButtonPressed, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.ButtonPressed, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Chip, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Chip, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Clone, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Clone, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Dirt, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Dirt, audioStream);
                    continue;
                }
                else if(fileName.StartsWith(GGConstants.SoundEffects.Door, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Door, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Exit, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Exit, audioStream);
                    continue;
                }
                if(fileName.StartsWith(GGConstants.SoundEffects.Fire, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Fire, audioStream);
                    continue;
                }
                if(fileName.StartsWith(GGConstants.SoundEffects.Get, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Get, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Ice, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Ice, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Item, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Item, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.KeyDoor, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.KeyDoor, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.NewWall, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.NewWall, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.OutOfTime, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.OutOfTime, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Push, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Push, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Slide, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Slide, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Socket, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Socket, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Splash, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Splash, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.BlueTeleporter, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.BlueTeleporter, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.RedTeleporter, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.RedTeleporter, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.GreenTeleporter, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.GreenTeleporter, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.YellowTeleporter, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.YellowTeleporter, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Teleporter, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Teleporter, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Thief, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Thief, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Wall, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Wall, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Water, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Water, audioStream);
                    continue;
                }
                if (fileName.StartsWith(GGConstants.SoundEffects.Win, StringComparison.InvariantCultureIgnoreCase))
                {
                    AddSoundEffect(GGConstants.SoundEffects.Win, audioStream);
                    continue;
                }

                #region Register sound effects by entity id

                int[] itemIDs = [
                    // Items
                    GGConstants.ByteCodes.Entities.RedKey,
                    GGConstants.ByteCodes.Entities.BlueKey,
                    GGConstants.ByteCodes.Entities.YellowKey,
                    GGConstants.ByteCodes.Entities.GreenKey,
                    GGConstants.ByteCodes.Entities.IceSkates,
                    GGConstants.ByteCodes.Entities.SuctionBoots,
                    GGConstants.ByteCodes.Entities.FireBoots,
                    GGConstants.ByteCodes.Entities.Flippers,
                    GGConstants.ByteCodes.Entities.TimeBonus,
                    GGConstants.ByteCodes.Entities.Stopwatch,
                    GGConstants.ByteCodes.Entities.Helmet,
                    GGConstants.ByteCodes.Entities.HikingBoots,
                    GGConstants.ByteCodes.Entities.BowlingBall,
                    GGConstants.ByteCodes.Entities.RailroadSign,
                    GGConstants.ByteCodes.Entities.PointFlag10,
                    GGConstants.ByteCodes.Entities.PointFlag100,
                    GGConstants.ByteCodes.Entities.PointFlag1000,
                    GGConstants.ByteCodes.Entities.PointFlag2X,
                    GGConstants.ByteCodes.Entities.SteelFoil,
                    GGConstants.ByteCodes.Entities.SecretEye,
                    GGConstants.ByteCodes.Entities.Bribe,
                    GGConstants.ByteCodes.Entities.SpeedBoots,
                    GGConstants.ByteCodes.Entities.Hook,
                    // Creatures
                    GGConstants.ByteCodes.Entities.Walker,
                    GGConstants.ByteCodes.Entities.Glider,
                    GGConstants.ByteCodes.Entities.BlueTank,
                    GGConstants.ByteCodes.Entities.Bug,
                    GGConstants.ByteCodes.Entities.Paramecium,
                    GGConstants.ByteCodes.Entities.Ball,
                    GGConstants.ByteCodes.Entities.Blob,
                    GGConstants.ByteCodes.Entities.DirtBlock,
                    GGConstants.ByteCodes.Entities.IceBlock,
                    GGConstants.ByteCodes.Entities.Teeth,
                    GGConstants.ByteCodes.Entities.Fireball,
                    GGConstants.ByteCodes.Entities.RedBomb,
                    GGConstants.ByteCodes.Entities.TimidTeeth,
                    GGConstants.ByteCodes.Entities.YellowTank,
                    GGConstants.ByteCodes.Entities.Rover,
                    GGConstants.ByteCodes.Entities.Ghost,
                    GGConstants.ByteCodes.Entities.MirrorPlayer,
                    GGConstants.ByteCodes.Entities.MirrorMelinda
                ];
                foreach (var id in itemIDs)
                {
                    string prefix = GGConstants.SoundEffects.EntitySoundEffectPrefix(id);
                    if (fileName.StartsWith(prefix, StringComparison.InvariantCultureIgnoreCase))
                    {
                        AddSoundEffect(prefix, audioStream);
                        continue;
                    }
                }

                #endregion
            }
        }


        private void AddSoundEffect(string prefix, AudioStream audioStream)
        {
            if(false == SoundEffects.ContainsKey(prefix))
            {
                SoundEffects[prefix] = [];
            }
            SoundEffects[prefix].Add(audioStream);
        }


        private AudioStream BuildAudioStream(string filePath)
        {
            try
            {
                GGLogger.DebugLogToFile($"Building audio stream from file {filePath}...");
                string extension = Path.GetExtension(filePath).ToLower();
                byte[] fileBytes = File.ReadAllBytes(filePath);
                switch (extension)
                {
                    case ".mp3":
                        GGLogger.DebugLogToFile("Building MP3 stream");
                        return new AudioStreamMP3() { Data = fileBytes };

                    case ".wav":
                        GGLogger.DebugLogToFile("Building WAV stream");
                        return new AudioStreamWav()
                        {
                            Data = fileBytes,
                            Format = AudioStreamWav.FormatEnum.Format16Bits,
                            MixRate = GalaxyGauntlet.Common.Global.GetWAVSampleRate(filePath)
                        };

                    case ".ogg":
                        GGLogger.DebugLogToFile("Building Ogg Vorbis stream");
                        return new AudioStreamOggVorbis() { ResourcePath = filePath };

                    default:
                        GGLogger.DebugLogToFile($"File extension {extension} is not supported.");
                        return null;
                }
            }
            catch (Exception error)
            {
                GGLogger.LogException($"Error occurred while building audio stream", error);
                return null;
            }
        }
    }
}
