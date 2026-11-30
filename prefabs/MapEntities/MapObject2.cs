using GalaxyGauntlet.scripts;
using System.Collections.Generic;

public partial class MapObject2(Vector2I coordinate) : Node2D
{
	public bool IsDead = false;

	public virtual string MapObjectName => "mapobj";

	public Vector2I Coordinate = coordinate;

    public bool IsHidden = false;

    public virtual bool RequiresDirectionByte => false;

	public virtual bool RequiresLowerLayerTile => false;

	public virtual bool AcceptsModifier => false;

	public virtual int SpriteFrameIndex => GGConstants.SpriteFrameIndexes.DebugSprite;

	public virtual int EntityID => GGConstants.ByteCodes.Entities.None;

	private AnimatedSprite2D Sprite;

	private AudioStreamPlayer2D Audio;


	#region Godot Overrides

	public override void _Ready()
	{
		try
		{
			GGLogger.DebugLogToFile($"Readying {nameof(MapObject2)} prefab. ({MapObjectName} at {Coordinate})");
			// Construct Sprite object
			Name = $"GG_{MapObjectName}";
			var spriteFrames = GameData.SpriteFrames 
				?? (SpriteFrames)GD.Load("res://sprite_frames/tile_sprites.tres");
			Sprite = new()
			{
				SpriteFrames = spriteFrames,
				TextureFilter = TextureFilterEnum.Nearest,
				Frame = SpriteFrameIndex,
				ZAsRelative = true
			};
			AddChild(Sprite);

			Audio = new()
			{
				Bus = "Sound Effects",
				MaxDistance = 100,
				Attenuation = 1.7f
			};
            AddChild(Audio);
			Audio.Position = Vector2I.Zero;
			GGLogger.DebugLogToFile($"Successfully readied {nameof(MapObject2)} prefab.");
		}
		catch(Exception error)
        {
            GGLogger.LogException($"Error occurred while readying {nameof(MapObject2)} prefab ({MapObjectName} at {Coordinate})", error);
        }
    }


	public override void _Process(double delta)
	{
		Sprite.Frame = SpriteFrameIndex;
		SetDisplayPosition();
	}


	#endregion


	public virtual void Kill()
	{
		try
		{
			GGLogger.DebugLogToFile($"Killing {MapObjectName} at {Coordinate}...");
			Visible = false;
			IsDead = true;
			var parent = GetParent();
			if(parent is null)
			{
				GGLogger.DebugLogToFile($"!!! No parent for {MapObjectName} at {Coordinate}");
			}
			if(this is MapCreature2 creature)
			{
				GameData.Map.RemoveCreatureFromProcessList(creature.CreatureID);
				if (GameData.Map.Creatures2[Coordinate.X, Coordinate.Y].CreatureID == creature.CreatureID)
				{
					GameData.Map.Creatures2[Coordinate.X, Coordinate.Y] = null;
				}
			}
			if(this is MapLynxCreature2 lynxCreature)
			{
				lynxCreature.Moving = 0;
				lynxCreature.ReleaseTileClaim();
				GameData.Map.RemoveLynxCreatureFromProcessList(lynxCreature.CreatureID);
				if (GameData.Map.LynxCreatures2[Coordinate.X, Coordinate.Y].CreatureID == lynxCreature.CreatureID)
				{
					GameData.Map.LynxCreatures2[Coordinate.X, Coordinate.Y] = null;
				}
			}
			parent?.RemoveChild(this);
			QueueFree();
        }
        catch (Exception error)
        {
            GGLogger.LogException($"Error occurred while killing {MapObjectName} at {Coordinate}", error);
        }
    }


	public virtual void AcceptModifier(byte[] modifierValues)
	{
		GGLogger.DebugLogToFile($"AcceptModifier method not implemented for {MapObjectName}");
	}


	public void PlaySoundEffect(params string[] soundNames)
	{
		string[] acceptedFileExtensions = [".mp3", ".wav"];
		string audioDirectory = "./custom/audio";
		foreach(string soundName in soundNames)
		{
			List<string> files = [];
			GGLogger.DebugLogToFile($"Locating sound effect file for sound \"{soundName}\"");
			foreach(string extension in acceptedFileExtensions)
			{
				var audioFiles = Directory.GetFiles(audioDirectory, $"{soundName}*{extension}");
				files.AddRange(audioFiles);
			}
			if(files.Count == 0)
			{
				continue;
			}

			RandomNumberGenerator rng = new();
			string file = files[rng.RandiRange(0, files.Count - 1)];
			byte[] fileBytes = File.ReadAllBytes(file);
			string fileExtension = Path.GetExtension(file).ToLower();
			AudioStream stream = fileExtension switch
			{
				".mp3" => new AudioStreamMP3()
				{
					Data = fileBytes,
					Loop = false
				},
				".wav" => new AudioStreamWav()
				{
					Data = fileBytes,
					LoopMode = AudioStreamWav.LoopModeEnum.Disabled,
					Format = AudioStreamWav.FormatEnum.Format16Bits,
					MixRate = GalaxyGauntlet.Common.Global.GetWAVSampleRate(file)
				},
				_ => throw new($"Audio file extension {fileExtension} is not supported")
			};

			Audio.Stream = stream;
			GGLogger.DebugLogToFile($"Playing sound effect at {Audio.GlobalPosition} from {file}");
			Audio.Play();
			return;
		}
	}


	public virtual void SetDisplayPosition()
	{
		if(IsHidden)
		{
			Visible = false;
			return;
		}

		var mapDimensions = GameData.Map.Dimensions;
		var playerCoordinate = GameData.Level.PlayerCoordinate;
		int viewportSize = GameData.Level.MapViewportSize;
		int offset = (viewportSize - 1) / 2;
		int minX = (mapDimensions.X - playerCoordinate.X) <= offset
			? mapDimensions.X - viewportSize
			: Mathf.Max(playerCoordinate.X - offset, 0);
		int maxX = Mathf.Min(minX + viewportSize - 1, mapDimensions.X);
		int minY = (mapDimensions.Y - playerCoordinate.Y <= offset)
			? mapDimensions.Y - viewportSize
			: Mathf.Max(playerCoordinate.Y - offset, 0);
		int maxY = Mathf.Min(minY + viewportSize - 1, mapDimensions.Y);
		if(minX > Coordinate.X || Coordinate.X > maxX
			|| minY > Coordinate.Y || Coordinate.Y > maxY)
		{
			Visible = false;
			return;
		}

		Visible = true;
		int xDelta = Coordinate.X - minX;
		int yDelta = Coordinate.Y - minY;
		Position = 32 * new Vector2I(xDelta - 1, yDelta - 1);
	}


	public static MapObject2 GetMapObject(int byteCode, Vector2I coordinate)
	{
		bool playerMissing = GameData.Level.PlayerCoordinate.X < 0;
		return byteCode switch
		{
			/* Tiles */
			GGConstants.ByteCodes.Entities.Floor => new FloorTile2(coordinate),
			GGConstants.ByteCodes.Entities.Wall => new WallTile2(coordinate),
			GGConstants.ByteCodes.Entities.Water => new WaterTile2(coordinate),
			GGConstants.ByteCodes.Entities.RedDoor => new RedDoorTile2(coordinate),
			GGConstants.ByteCodes.Entities.BlueDoor => new BlueDoorTile2(coordinate),
			GGConstants.ByteCodes.Entities.YellowDoor => new YellowDoorTile2(coordinate),
			GGConstants.ByteCodes.Entities.GreenDoor => new GreenDoorTile2(coordinate),
			GGConstants.ByteCodes.Entities.HintPanel => new HintTile2(coordinate),
			GGConstants.ByteCodes.Entities.Exit => new ExitTile2(coordinate),
			GGConstants.ByteCodes.Entities.Socket => new SocketTile2(coordinate),
			GGConstants.ByteCodes.Entities.Fire => new FireTile2(coordinate),
			GGConstants.ByteCodes.Entities.IceTile
				or GGConstants.ByteCodes.Entities.Ice_NE
				or GGConstants.ByteCodes.Entities.Ice_NW
				or GGConstants.ByteCodes.Entities.Ice_SE
				or GGConstants.ByteCodes.Entities.Ice_SW => new IceTile2(byteCode, coordinate),
			GGConstants.ByteCodes.Entities.ForceFloor_N
				or GGConstants.ByteCodes.Entities.ForceFloor_E
				or GGConstants.ByteCodes.Entities.ForceFloor_S
				or GGConstants.ByteCodes.Entities.ForceFloor_W
				or GGConstants.ByteCodes.Entities.ForceFloor_R => new ForceFloorTile2(byteCode, coordinate),
			GGConstants.ByteCodes.Entities.BlueButton => new BlueButtonTile2(coordinate),
			GGConstants.ByteCodes.Entities.GreenButton => new GreenButtonTile2(coordinate),
			GGConstants.ByteCodes.Entities.GreenToggleFloor => new GreenToggleTile2(false, coordinate),
			GGConstants.ByteCodes.Entities.GreenToggleWall => new GreenToggleTile2(true, coordinate),
			GGConstants.ByteCodes.Entities.RedButton => new RedButtonTile2(coordinate),
			GGConstants.ByteCodes.Entities.CloneMachine
				or GGConstants.ByteCodes.Entities.CloneMachine_V1 => new CloneMachineTile2(coordinate),
			GGConstants.ByteCodes.Entities.BrownButton => new BrownButtonTile2(coordinate),
			GGConstants.ByteCodes.Entities.TrapActive => new TrapTile2(coordinate),
			GGConstants.ByteCodes.Entities.ToolThief => new ToolThiefTile2(coordinate),
			GGConstants.ByteCodes.Entities.BlueWall => new BlueWallTile2(true, coordinate),
            GGConstants.ByteCodes.Entities.FakeBlueWall => new BlueWallTile2(false, coordinate),
			GGConstants.ByteCodes.Entities.HiddenWall => new HiddenWallTile2(coordinate),
			GGConstants.ByteCodes.Entities.InvisibleWall => new InvisibleWallTile2(coordinate),
			GGConstants.ByteCodes.Entities.BlueTeleporter => new BlueTeleporterTile2(coordinate),
			GGConstants.ByteCodes.Entities.RedTeleporter => new RedTeleporterTile2(coordinate),
			GGConstants.ByteCodes.Entities.GreenTeleporter => new GreenTeleporterTile2(coordinate),
			GGConstants.ByteCodes.Entities.Gravel => new GravelTile2(coordinate),
			GGConstants.ByteCodes.Entities.Dirt => new DirtTile2(coordinate),
			GGConstants.ByteCodes.Entities.RecessedWall => new RecessedWallTile2(coordinate),

            /* Thin Wall or Canopy */
            GGConstants.ByteCodes.Entities.ThinWall_E => new ThinWallOrCanopy2(coordinate, 2),
			GGConstants.ByteCodes.Entities.ThinWall_S => new ThinWallOrCanopy2(coordinate, 4),
			GGConstants.ByteCodes.Entities.ThinWall_SE => new ThinWallOrCanopy2(coordinate, 6),
			GGConstants.ByteCodes.Entities.ThinWallOrCanopy => new ThinWallOrCanopy2(coordinate),

			/* Items */
			GGConstants.ByteCodes.Entities.Chip 
				or GGConstants.ByteCodes.Entities.ExtraChip => new ChipItem2(coordinate),
			GGConstants.ByteCodes.Entities.RedKey => new RedKeyItem2(coordinate),
			GGConstants.ByteCodes.Entities.BlueKey => new BlueKeyItem2(coordinate),
			GGConstants.ByteCodes.Entities.YellowKey => new YellowKeyItem2(coordinate),
			GGConstants.ByteCodes.Entities.GreenKey => new GreenKeyItem2(coordinate),
			GGConstants.ByteCodes.Entities.Flippers => new FlippersItem2(coordinate),
			GGConstants.ByteCodes.Entities.FireBoots => new FireBootsItem2(coordinate),
			GGConstants.ByteCodes.Entities.SuctionBoots => new SuctionBootsItem2(coordinate),
			GGConstants.ByteCodes.Entities.IceSkates => new IceSkatesItem2(coordinate),
			GGConstants.ByteCodes.Entities.Helmet => new HelmetItem2(coordinate),
			GGConstants.ByteCodes.Entities.SecretEye => new SecretEyeItem2(coordinate),

			/* Creatures */
			GGConstants.ByteCodes.Entities.Player => new LynxPlayer2(playerMissing, coordinate),
			GGConstants.ByteCodes.Entities.Bug => new LynxBugCreature2(coordinate),
			GGConstants.ByteCodes.Entities.DirtBlock => new LynxDirtBlockCreature2(coordinate),
			GGConstants.ByteCodes.Entities.RedBomb => new LynxRedBombCreature2(coordinate),
			GGConstants.ByteCodes.Entities.BlueTank => new LynxBlueTankCreature2(coordinate),
			GGConstants.ByteCodes.Entities.Ball => new LynxBallCreature2(coordinate),
			GGConstants.ByteCodes.Entities.Glider => new LynxGliderCreature2(coordinate),
			GGConstants.ByteCodes.Entities.Fireball => new LynxFireballCreature2(coordinate),
			GGConstants.ByteCodes.Entities.Teeth => new LynxTeethCreature2(coordinate),
			GGConstants.ByteCodes.Entities.Walker => new LynxWalkerCreature2(coordinate),
			GGConstants.ByteCodes.Entities.Paramecium => new LynxParameciumCreature2(coordinate),
			GGConstants.ByteCodes.Entities.Blob => new LynxBlobCreature2(coordinate),

			/* Other */
			GGConstants.ByteCodes.Entities.Modifier_8Bit
				or GGConstants.ByteCodes.Entities.Modifier_16Bit
				or GGConstants.ByteCodes.Entities.Modifier_32Bit => null,
			_ => LogUnknownObject(byteCode, coordinate)
		};
	}


	private static MapObject2 LogUnknownObject(int byteCode, Vector2I coordinate)
	{
        GGLogger.LogToFile($"Map entity with code 0x{byteCode:X2} not recognized");
		return new(coordinate);
	}
}
