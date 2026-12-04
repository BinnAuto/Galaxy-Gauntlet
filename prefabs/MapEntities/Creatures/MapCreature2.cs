using GalaxyGauntlet.prefabs.MapEntities;
using GalaxyGauntlet.scripts;
using System.Collections.Generic;
using System.Linq;

public class CreatureStateFlags
{
	#region MSCC Flags

	public const int Released = 0x01;
	public const int Cloning = 0x02;
	public const int HasMoved = 0x04;
	public const int Turning = 0x08;
	public const int Slipping = 0x10;
	public const int Sliding = 0x20;
	public const int DeferPush = 0x40;
	public const int Mutant = 0x80;

	#endregion


	#region Lynx Flags

	public const int ForceDirection = 0x0F;
	public const int SlideToken = 0x10;
	public const int Reverse = 0x20;
	public const int Pushed = 0x40;
	public const int Teleported = 0x80;

	#endregion
}

public static class CanMakeMoveFlags
{
    #region MSCC Flags

    /// <summary>
    /// Automatically assumes that the creature can leave the 
    /// tile they are currently on.
    /// </summary>
    public const int NoLeaveCheck = 0x01;

	/// <summary>
	/// Causes blue walls and hidden walls to remain unexposed.
	/// </summary>
	public const int NoExposeWalls = 0x02;

	/// <summary>
	/// Creature will not be prevented from moving by another creature in the way.
	/// </summary>
	public const int CloneCantBlock = 0x04;

	/// <summary>
	/// Prevents the player from pushing any blocks.
	/// </summary>
	public const int NoPushing = 0x08;

	/// <summary>
	/// Indicates to block-pushing logic that the player is moving
	/// through a teleporter.
	/// </summary>
	public const int TeleportPush = 0x10;

	/// <summary>
	/// Causes bugs and walkers to walk directly into fire.
	/// </summary>
	public const int NoFireCheck = 0x20;

	/// <summary>
	/// Causes buttons pressed by pushed blocks to take effect immediately.
	/// </summary>
	public const int NoDeferButtons = 0x40;

	#endregion


	#region Lynx Flags

	public const int Releasing = 0x0001;
	public const int ClearAnimations = 0x0002;
	public const int StartMovement = 0x0004;
	public const int PushBlocks = 0x0008;
	public const int PushBlocksNow = 0x0010;

	#endregion
}

public partial class MapCreature2(Vector2I coordinate) : MapObject2(coordinate)
{
	public static int CreatureOfFocus = -1;

	public int CreatureState = 0;

	public int CreatureID = GameData.Map.GetNextCreatureID();

	public override bool RequiresDirectionByte => true;

	public override bool RequiresLowerLayerTile => true;

	/// <summary>
	/// Determines if this creature is of type Player
	/// </summary>
	public bool IsPlayer => (EntityID == GGConstants.ByteCodes.Entities.Player);

	public EntityOrientation Orientation = EntityOrientation.North;

	public Vector2I Dir { get; protected set; } = Vector2I.Zero;

	public Vector2I TDir { get; set; } = Vector2I.Zero;

	public Vector2I SlipDirection = Vector2I.Zero;

	public List<MapItem2> Inventory = [];

	private Button FocusButton;

	public bool IsInSliplist
	{
		get
		{
			return (CreatureState & (CreatureStateFlags.Slipping | CreatureStateFlags.Sliding)) != 0;
		}
	}

	public Vector2I Forward
	{
		get
		{
			return Orientation.ToVector();
		}
	}


	public override void _Ready()
	{
		try
		{
			GGLogger.DebugLogToFile($"Readying {nameof(MapCreature2)} prefab... ({MapObjectName} at {Coordinate})");
			base._Ready();
			ZIndex = GGConstants.ZIndexes.Creature;

			FocusButton = new()
			{
				Position = -16 * Vector2.One,
				Size = 32 * Vector2.One,
				Modulate = Godot.Color.Color8(0, 0, 0, 0)
			};
			FocusButton.Pressed += () => { CreatureOfFocus = CreatureID; GD.Print(CreatureID); };
			AddChild(FocusButton);
            GGLogger.DebugLogToFile($"Successfully readied {nameof(MapCreature2)}. ({MapObjectName} at {Coordinate})");
        }
        catch (Exception error)
        {
            GGLogger.LogException($"Error occurred while readying {nameof(MapCreature2)} prefab", error);
        }
    }

	#region Movement logic methods

	public virtual void ChooseMove()
	{
		if(HasState(CreatureStateFlags.Slipping))
		{
			FocusCreatureLog("Currently slipping");
			TDir = Vector2I.Zero;
		}
		else
		{
			// ChooseCreatureMove
			Vector2I[] moveChoices = [
				Vector2I.Zero
				, Vector2I.Zero
				, Vector2I.Zero
				, Vector2I.Zero
			];
			TDir = Vector2I.Zero;

			#region Entity and Tick Checks

			if (EntityID == GGConstants.ByteCodes.Entities.DirtBlock)
			{
				return;
			}
			if((GameData.Level.CurrentTick & 2) != 0)
			{
				return;
			}
			if(EntityID == GGConstants.ByteCodes.Entities.Teeth
				|| EntityID == GGConstants.ByteCodes.Entities.Blob)
			{
				if(((GameData.Level.CurrentTick + GameData.Level.SteppingOffset) & 4) != 0)
				{
					return;
				}
			}

			#endregion

			var currentTile = GameData.Map.GetTile2(Coordinate);

			if(HasState(CreatureStateFlags.Turning)) {
				CreatureState &= ~(CreatureStateFlags.Turning | CreatureStateFlags.HasMoved);
				UpdateCreature();
			}
			if(HasState(CreatureStateFlags.HasMoved))
			{
				// TODO? Stalled tank
			}

			if(HasState(CreatureStateFlags.Slipping) || HasState(CreatureStateFlags.Sliding))
			{
				return;
			}

			Vector2I pDir = Orientation.ToVector();

			#region Set Choices array

			if (currentTile is CloneMachineTile2 || currentTile is TrapTile2)
			{
				// Behavior in cloning machine or in trap
				switch(EntityID)
				{
					case GGConstants.ByteCodes.Entities.BlueTank:
					case GGConstants.ByteCodes.Entities.Ball:
					case GGConstants.ByteCodes.Entities.Glider:
					case GGConstants.ByteCodes.Entities.Fireball:
					case GGConstants.ByteCodes.Entities.Walker:
						moveChoices[0] = Forward;
						break;

					case GGConstants.ByteCodes.Entities.Blob:
						moveChoices = [
							Forward
							, Left().ToVector()
							, Back().ToVector()
							, Right().ToVector()
						];
						Random.Shared.Shuffle(moveChoices);
						break;

					case GGConstants.ByteCodes.Entities.Bug:
						moveChoices = [
							Left().ToVector()
							, Forward
							, Right().ToVector()
							, Back().ToVector()
						];
						break;

					case GGConstants.ByteCodes.Entities.Paramecium:
						moveChoices = [
							Right().ToVector()
							, Forward
							, Left().ToVector()
							, Back().ToVector()
						];
						break;
					
					case GGConstants.ByteCodes.Entities.Teeth:
						return;

					default:
                        GalaxyGauntlet.Common.GGLogger.LogToFile($"Unknown creature 0x{base.EntityID:X2} trying to move");
						return;
				}
			}
			else
			{
				// Normal behavior
				switch (EntityID)
				{
					case GGConstants.ByteCodes.Entities.BlueTank:
						moveChoices[0] = Forward;
						break;

					case GGConstants.ByteCodes.Entities.Ball:
						moveChoices[0] = Forward;
						moveChoices[1] = Back().ToVector();
						break;

					case GGConstants.ByteCodes.Entities.Glider:
						moveChoices = [
							Forward
							, Left().ToVector()
							, Right().ToVector()
							, Back().ToVector()
						];
						break;

					case GGConstants.ByteCodes.Entities.Fireball:
						moveChoices = [
							Forward
							, Right().ToVector()
							, Left().ToVector()
							, Back().ToVector()
						];
						break;

					case GGConstants.ByteCodes.Entities.Walker:
						moveChoices = [
							Left().ToVector()
							, Back().ToVector()
							, Right().ToVector()
						];
						Random.Shared.Shuffle(moveChoices);
						moveChoices = moveChoices.Prepend(Forward).ToArray();
						break;

					case GGConstants.ByteCodes.Entities.Blob:
						moveChoices = [
							Forward
							, Left().ToVector()
							, Back().ToVector()
							, Right().ToVector()
						];
						Random.Shared.Shuffle(moveChoices);
						break;

					case GGConstants.ByteCodes.Entities.Bug:
						moveChoices = [
							Left().ToVector()
							, Forward
							, Right().ToVector()
							, Back().ToVector()
						];
						break;

					case GGConstants.ByteCodes.Entities.Paramecium:
						moveChoices = [
							Right().ToVector()
							, Forward
							, Left().ToVector()
							, Back().ToVector()
						];
						break;

					case GGConstants.ByteCodes.Entities.Teeth:
						if(Coordinate == GameData.Level.PlayerCoordinate)
						{
							// Teeth is on Player. No movement needed.
							return;
						}

						var chipPosition = GameData.Level.PlayerCoordinate;
						var delta = chipPosition - Coordinate;
						Vector2I choiceY = (delta.Y < 0) ? new(0, -1)
							: (delta.Y > 0) ? new(0, 1) : Vector2I.Zero;
						delta.Y = Math.Abs(delta.Y);
						Vector2I choiceX = (delta.X < 0) ? new(-1, 0)
							: (delta.X > 0) ? new(1, 0) : Vector2I.Zero;
						delta.X = Math.Abs(delta.X);
						moveChoices = (delta.X > delta.Y)
							? [choiceX, choiceY] : [choiceY, choiceX];
						pDir = moveChoices[0];
						break;

					default:
                        GalaxyGauntlet.Common.GGLogger.LogToFile($"Unknown creature 0x{base.EntityID:X2} trying to move");
						return;
				}
			}

			#endregion

			for(int i = 0; i < moveChoices.Length; i++)
			{
				if (moveChoices[i] == Vector2I.Zero)
				{
					break;
				}

				TDir = moveChoices[i];
				if(CanMakeMove(TDir, 0))
				{
					return;
				}
			}

			// Below only runs if all movement checks have failed

			if(EntityID == GGConstants.ByteCodes.Entities.BlueTank)
			{
				if(HasState(CreatureStateFlags.Released)
					|| currentTile is not TrapTile2)
				{
					CreatureState |= CreatureStateFlags.HasMoved;
				}
				TDir = Vector2I.Zero; // Handle "stacked tanks"?
			}
			else
			{
				TDir = pDir; // Handle "stacked tanks"?
			}
		}
	}


	public virtual bool AdvanceCreature(Vector2I direction)
	{
		if(direction == Vector2I.Zero)
		{
			return true;
		}

		if(false == StartMovement(direction))
		{
			if(IsPlayer)
			{
				ResetButtons();
				// Can't move sound effect
			}
			return false;
		}

		if (IsPlayer)
		{
			GameData.Level.ChipTick = HasState(CreatureStateFlags.Sliding)
				? 2 : 0;
		}

		EndMovement(direction);
		if(IsPlayer)
		{
			HandleButtons();
		}

		return true;
	}


	public bool StartMovement(Vector2I direction)
	{
		var currentTile = GameData.Map.GetTile2(Coordinate);
        if (false == CanMakeMove(direction, 0))
		{
			if(IsPlayer
				|| (currentTile is not TrapTile2
					&& currentTile is not CloneMachineTile2
					&& false == HasState(CreatureStateFlags.Slipping)))
			{
				if(false == IsPlayer
					|| direction != Vector2I.Zero)
				{
					Dir = direction;
				}
				UpdateCreature();
			}
			return false;
		}

		if(currentTile is TrapTile2)
		{
			// Assume creature has been released
			if(HasState(CreatureStateFlags.Mutant))
			{
				currentTile.FloorState &= ~(FloorStateFlags.HasMutant);
			}
		}
		CreatureState &= ~(CreatureStateFlags.Released);
		Dir = direction;
		return true;
	}


	public void EndMovement(Vector2I direction)
    {
        var currentCoordinate = Coordinate.Clone();
		var destinationCoordinate = Coordinate + direction;

		var currentTile = GameData.Map.GetTile2(currentCoordinate);
		var destinationTile = GameData.Map.GetTile2(destinationCoordinate);
		var destinationItem = GameData.Map.GetItem2(destinationCoordinate);
		var destinationCreature = GameData.Map.GetCreature(destinationCoordinate);

		if (this is Player2)
		{
			Player2 thisPlayer = (Player2)this;
			if(false == thisPlayer.IsRealPlayer)
			{
				return;
			}

			switch (destinationTile.EntityID)
			{
				case GGConstants.ByteCodes.Entities.Water:
					if(false == HasItem(new FlippersItem2(Vector2I.Zero)))
					{
						thisPlayer.PlayerStatus = PlayerStatus.Drowned;
						GameData.Map.PlaySoundEffect(destinationTile.Coordinate, GGConstants.SoundEffects.Splash, GGConstants.SoundEffects.Bummer);
						GameData.Level.DeathMessage = GGConstants.DeathMessages.Water;
					}
					break;

				case GGConstants.ByteCodes.Entities.Fire:
					if(false == HasItem(new FireBootsItem2(Vector2I.Zero)))
					{
						thisPlayer.PlayerStatus = PlayerStatus.Burned;
                        GameData.Map.PlaySoundEffect(destinationTile.Coordinate, GGConstants.SoundEffects.Fire, GGConstants.SoundEffects.Bummer);
                        GameData.Level.DeathMessage = GGConstants.DeathMessages.Fire;
                    }
					break;

				case GGConstants.ByteCodes.Entities.Dirt:
				case GGConstants.ByteCodes.Entities.FakeBlueWall:
					GameData.Map.SetTile(new FloorTile2(destinationCoordinate));
					break;

				case GGConstants.ByteCodes.Entities.RecessedWall:
					GameData.Map.SetTile(new WallTile2(destinationCoordinate));
					break;

				case GGConstants.ByteCodes.Entities.RedDoor:
				case GGConstants.ByteCodes.Entities.BlueDoor:
				case GGConstants.ByteCodes.Entities.YellowDoor:
				case GGConstants.ByteCodes.Entities.GreenDoor:
					// Assume open check has already happened
					GameData.Map.SetTile(new FloorTile2(destinationCoordinate));
					break;

				case GGConstants.ByteCodes.Entities.ToolThief:
					StealTools();
					break;

				case GGConstants.ByteCodes.Entities.KeyThief:
					StealKeys();
					break;

				case GGConstants.ByteCodes.Entities.Socket:
					if(false == GameData.Level.ChipRequirementMet)
					{
						return;
					}

					GameData.Map.SetTile(new FloorTile2(destinationCoordinate));
					break;
			}
			if (destinationItem is not null)
			{
				switch (destinationItem.EntityID)
				{
					case GGConstants.ByteCodes.Entities.IceSkates:
					case GGConstants.ByteCodes.Entities.FireBoots:
					case GGConstants.ByteCodes.Entities.SuctionBoots:
					case GGConstants.ByteCodes.Entities.Flippers:
					case GGConstants.ByteCodes.Entities.RedKey:
					case GGConstants.ByteCodes.Entities.BlueKey:
					case GGConstants.ByteCodes.Entities.YellowKey:
					case GGConstants.ByteCodes.Entities.GreenKey:
						PickUpItem(destinationItem);
						break;

					case GGConstants.ByteCodes.Entities.Chip:
					case GGConstants.ByteCodes.Entities.ExtraChip:
						var chipItem = (ChipItem2)destinationItem;
						GameData.OnChipCollected(chipItem);
						break;
				}
			}
			if(destinationCreature is not null)
			{
				switch(destinationCreature.EntityID)
				{
					case GGConstants.ByteCodes.Entities.RedBomb:
						thisPlayer.PlayerStatus = PlayerStatus.Bombed;
                        GameData.Map.PlaySoundEffect(destinationCreature.Coordinate
							, GGConstants.SoundEffects.EntitySoundEffectPrefix(destinationCreature.EntityID)
							, GGConstants.SoundEffects.Boom
							, GGConstants.SoundEffects.Bummer);
                        GameData.Level.DeathMessage = GGConstants.DeathMessages.Bombs;
						break;

					default:
						if(false == thisPlayer.HasItem(new HelmetItem2(Vector2I.Zero)))
						{
							thisPlayer.PlayerStatus = PlayerStatus.Collided;
                            GameData.Map.PlaySoundEffect(destinationCreature.Coordinate
                                , GGConstants.SoundEffects.EntitySoundEffectPrefix(destinationCreature.EntityID)
                                , GGConstants.SoundEffects.Bummer);
                            GameData.Level.DeathMessage = GGConstants.DeathMessages.Monsters;
						}
						break;
				}
			}
		}
		else if(EntityID == GGConstants.ByteCodes.Entities.DirtBlock)
		{
			if(destinationTile is WaterTile2)
			{
				GameData.Map.SetTile(new DirtTile2(destinationCoordinate));
				GameData.Map.PlaySoundEffect(destinationTile.Coordinate
					, GGConstants.SoundEffects.Splash);
				Kill();
			}
			if(destinationCreature is RedBombCreature2)
            {
                GameData.Map.PlaySoundEffect(destinationCreature.Coordinate
                    , GGConstants.SoundEffects.EntitySoundEffectPrefix(destinationCreature.EntityID)
                    , GGConstants.SoundEffects.Boom);
                destinationCreature.Kill();
				Kill();
			}
			if(destinationCreature is Player2 player)
			{
				if(player.IsRealPlayer)
                {
                    GameData.Map.PlaySoundEffect(destinationCreature.Coordinate
                        , GGConstants.SoundEffects.EntitySoundEffectPrefix(EntityID)
                        , GGConstants.SoundEffects.Bummer);
                    GameData.Level.DeathMessage = GGConstants.DeathMessages.MovingBlocks;
				}
				else
				{ 
					player.Kill();
				}
			}
			if(destinationTile is BlueTeleporterTile2)
			{
				if((destinationTile.FloorState & FloorStateFlags.Broken) == 0)
				{
					destinationCoordinate = BlueTeleportCreature(destinationCoordinate);
				}
			}
		}
		else
		{
			if((destinationTile is WaterTile2 && EntityID != GGConstants.ByteCodes.Entities.Glider)
				|| (destinationTile is FireTile2 && EntityID != GGConstants.ByteCodes.Entities.Fireball))
			{
				Kill();
            }
            if (destinationCreature is RedBombCreature2)
            {
				GameData.Map.PlaySoundEffect(destinationCreature.Coordinate
					, GGConstants.SoundEffects.EntitySoundEffectPrefix(destinationCreature.EntityID)
					, GGConstants.SoundEffects.Boom);
                destinationCreature.Kill();
                Kill();
            }
			if(destinationCreature is Player2)
			{
				Player2 player = (Player2)destinationCreature;
				if(false == player.IsRealPlayer)
				{
					player.Kill();
				}
				else if (false == player.HasItem(new HelmetItem2(Vector2I.Zero)))
                {
					GameData.Map.PlaySoundEffect(destinationCreature.Coordinate
						, GGConstants.SoundEffects.EntitySoundEffectPrefix(EntityID)
						, GGConstants.SoundEffects.Bummer);
                    GameData.Level.DeathMessage = GGConstants.DeathMessages.Monsters;
				}
            }
            if (destinationTile is BlueTeleporterTile2)
            {
                if ((destinationTile.FloorState & FloorStateFlags.Broken) == 0)
                {
                    destinationCoordinate = BlueTeleportCreature(destinationCoordinate);
                }
            }
        }

		if(IsDead)
		{
			GameData.Map.RemoveCreature(Coordinate);
			if(currentTile is CloneMachineTile2)
			{
				currentTile.FloorState &= ~(FloorStateFlags.Cloning);
			}
			return;
		}

		// Blue teleporter
		if(IsPlayer 
			&& destinationTile is BlueTeleporterTile2 
			&& false == destinationTile.HasFloorState(FloorStateFlags.Broken))
		{
			Vector2I startingPosition = destinationCoordinate;
			destinationCoordinate = BlueTeleportCreature(destinationCoordinate);
			// TODO: Block logic
		}

		SetCoordinateAndOrientation(destinationCoordinate);

		// Button logic
		if(destinationTile is ButtonTile2 button)
		{
			GameData.Map.PlaySoundEffect(destinationTile.Coordinate
				, GGConstants.SoundEffects.ButtonPressed);
			switch(button.EntityID)
			{
				case GGConstants.ByteCodes.Entities.BlueButton:
					if(HasState(CreatureStateFlags.DeferPush))
					{
						button.FloorState |= FloorStateFlags.ButtonDown;
						break;
					}
					else
					{
						GameData.BlueButtonPressed(destinationCoordinate);
					}
					break;

				case GGConstants.ByteCodes.Entities.GreenButton:
					if (HasState(CreatureStateFlags.DeferPush))
					{
						button.FloorState |= FloorStateFlags.ButtonDown;
					}
					else
					{
						GD.Print($"{MapObjectName} is pressing the green button");
						GameData.GreenButtonPressed(destinationCoordinate);
					}
					break;

				case GGConstants.ByteCodes.Entities.RedButton:
					if (HasState(CreatureStateFlags.DeferPush))
					{
						button.FloorState |= FloorStateFlags.ButtonDown;
					}
					else
					{
						GameData.RedButtonPressed(destinationCoordinate);
					}
					break;

				case GGConstants.ByteCodes.Entities.BrownButton:
					if (HasState(CreatureStateFlags.DeferPush))
					{
						button.FloorState |= FloorStateFlags.ButtonDown;
					}
					else
					{
						GameData.BrownButtonPressed(destinationCoordinate);
					}
					break;
			}
		}

		// TODO: Squish patch

		if(currentTile is CloneMachineTile2)
		{
			currentTile.FloorState &= ~(FloorStateFlags.Cloning);
		}

		if(destinationTile is TrapTile2 trapTile)
		{
			if(false == trapTile.IsActive)
			{
				CreatureState |= CreatureStateFlags.Released;
			}
		}

		// TODO Set completed status
		if(IsPlayer)
		{

		}
		else
		{

		}

		bool wasSlipping = HasState(CreatureStateFlags.Slipping | CreatureStateFlags.Sliding);

		if(destinationTile is BlueTeleporterTile2)
		{
			StartFloorMovement(destinationTile, Vector2I.Zero);
		}
        else if (destinationTile is IceTile2
			&& (false == IsPlayer || false == HasItem(new IceSkatesItem2(Vector2I.Zero))))
		{
			StartFloorMovement(destinationTile, Vector2I.Zero);
		}
		else if(destinationTile is ForceFloorTile2
            && (false == IsPlayer || false == HasItem(new SuctionBootsItem2(Vector2I.Zero))))
        {
            StartFloorMovement(destinationTile, Vector2I.Zero);
        }
		else if(destinationTile is TrapTile2 && EntityID == GGConstants.ByteCodes.Entities.DirtBlock && wasSlipping)
		{
			StartFloorMovement(destinationTile, Vector2I.Zero);
		}
		else
		{
			CreatureState &= ~(CreatureStateFlags.Slipping | CreatureStateFlags.Sliding);
		}

		if(false == wasSlipping && (false == IsPlayer || ((CreatureState & (CreatureStateFlags.Slipping | CreatureStateFlags.Sliding)) != 0)))
		{
			// Controller direction = get slip direction
		}
    }


	public void StartFloorMovement(MapTile2 tile, Vector2I direction)
	{
		var initialDirection = direction.Clone();
		CreatureState &= ~(CreatureStateFlags.Slipping | CreatureStateFlags.Sliding);

		if(tile is IceTile2 iceFloor)
		{
			if(direction == Vector2I.Zero)
            {
                initialDirection = iceFloor.SetCreatureDirection(Forward);
			}
		}
		else if(tile is ForceFloorTile2 forceFloor)
		{
			initialDirection = forceFloor.GetInfluenceDirection();
		}
		else if(tile is BlueTeleporterTile2)
		{
			if(direction == Vector2I.Zero)
			{
				initialDirection = Forward;
			}
		}
		else if(tile is TrapTile2 && EntityID == GGConstants.ByteCodes.Entities.DirtBlock)
		{
			initialDirection = Forward;
		}
		else if(false == IsPlayer)
		{
			return;
		}
		else
		{
			direction = Forward;
		}

		if(IsPlayer)
		{
			if(tile is IceTile2 || (tile is BlueTeleporterTile2 && initialDirection != Vector2I.Zero))
			{
				CreatureState |= CreatureStateFlags.Slipping;
			}
			else
			{
				CreatureState |= CreatureStateFlags.Sliding;
			}
		}
		else
		{
			CreatureState |= CreatureStateFlags.Slipping;
		}
		SetOrientation(initialDirection);
		SlipDirection = initialDirection;
	}


	public void EndFloorMovement()
    {
        CreatureState &= ~(CreatureStateFlags.Slipping | CreatureStateFlags.Sliding);
	}


	// Updates the creature's display on the grid. Is this even needed?
	public virtual void UpdateCreature()
	{
		/*
		var currentTile = GameData.Map.GetTile2(Coordinate);
		if(EntityID == GGConstants.ByteCodes.Entities.DirtBlock)
		{
			return;
		}
		if(IsPlayer)
		{
			// TODO
		}

		Vector2I direction = Dir;
		if(HasState(CreatureStateFlags.Turning))
		{
			Orientation = Right();
		}
		// TODO
		*/
	}


	public virtual bool CanMakeMove(Vector2I direction, int flags)
	{
		var destinationCoordinate = Coordinate + direction;
		FocusCreatureLog($"Can {MapObjectName} move from {Coordinate} to {destinationCoordinate}?");
		SetOrientation(direction);
		if(false == GameData.Map.IsWithinBoundaries(destinationCoordinate))
		{
			FocusCreatureLog("No, destination is not in the map.");
			return false;
		}

		var currentTile = GameData.Map.GetTile2(Coordinate);

		var destinationTile = GameData.Map.GetTile2(destinationCoordinate);
		var destinationCreature = GameData.Map.GetCreature(destinationCoordinate);
		var destinationItem = GameData.Map.GetItem2(destinationCoordinate);

		if((flags & CanMakeMoveFlags.NoLeaveCheck) == 0)
		{
			var currentThinWall = GameData.Map.GetThinWall(Coordinate);
			if(currentThinWall is not null)
			{
				if(false == currentThinWall.CreatureCanExit(direction))
                {
                    FocusCreatureLog("No, they cannot exit the thin wall from that direction.");
                    return false;
				}
			}
			if(currentTile is TrapTile2)
			{
				if(false == HasState(CreatureStateFlags.Released))
                {
                    FocusCreatureLog("No, they are not released from the trap.");
                    return false;
				}
			}
		}

		var destinationThinWall = GameData.Map.GetThinWall(destinationCoordinate);
		if(destinationThinWall is not null)
		{
			if(false == destinationThinWall.CreatureCanEnter(direction))
            {
                FocusCreatureLog("No, they cannot enter the thin wall from that direction.");
                return false;
			}
		}

		if(this is Player2)
		{
			Player2 thisPlayer = (Player2)this;

			#region Entry Law checks

			// Tile
			var entryLaw = EntryLaws.Laws.GetValueOrDefault(destinationTile.EntityID);
			if (entryLaw is null)
			{
				GD.Print($"Entry law for entity {destinationTile.MapObjectName} not found.");
			}
			else
			{
				if (false == entryLaw.CanPlayerEnter(direction))
				{
					FocusCreatureLog($"No, you cannot enter a {destinationTile.MapObjectName} from that direction.");
					return false;
				}
			}

			#endregion

			#region Socket Check

			if (destinationTile.EntityID == GGConstants.ByteCodes.Entities.Socket)
			{
				if (false == GameData.Level.ChipRequirementMet)
                {
                    FocusCreatureLog($"No, you have not collected the required amount of chips.");
                    return false;
				}
			}

			#endregion

			if(destinationTile is KeyDoorTile2 keyDoor)
			{
				if(false == keyDoor.CanOpen(this))
                {
                    FocusCreatureLog($"No, you cannot open the door.");
                    return false;
				}
				GameData.Map.PlaySoundEffect(destinationTile.Coordinate
					, GGConstants.SoundEffects.KeyDoor
					, GGConstants.SoundEffects.Door);
			}

			if(destinationTile is BlueWallTile2 blueWall)
			{
				if(blueWall.IsReal)
				{
					GameData.Map.SetTile(new WallTile2(destinationCoordinate));
                    FocusCreatureLog($"No, the blue wall is real.");
                    return false;
				}
			}

			if(destinationTile is HiddenWallTile2)
			{
				GameData.Map.SetTile(new WallTile2(destinationCoordinate));
                FocusCreatureLog($"No, the wall is hidden.");
                return false;
			}

			if(destinationTile is InvisibleWallTile2)
            {
                FocusCreatureLog($"No, the wall is invisible.");
                return false;
			}

			if(destinationCreature is DirtBlockCreature2 dirtBlock)
			{
				if(false == dirtBlock.CanPushBlock(direction, flags))
                {
                    FocusCreatureLog($"No, the block cannot be pushed.");
                    return false;
				}
				else if ((flags & CanMakeMoveFlags.NoPushing) != 0)
				{
					return false;
				}
				if (destinationTile is CloneMachineTile2)
				{
					return false;
				}
				return CanMakeMove(direction, flags | CanMakeMoveFlags.NoPushing);
			}

			if(destinationCreature is not null)
			{
				if(HasItem(new HelmetItem2(Vector2I.Zero)))
                {
                    FocusCreatureLog($"No, you have a helmet.");
                    return false;
				}
				thisPlayer.PlayerStatus = PlayerStatus.Collided;
			}
		}
		else if(EntityID == GGConstants.ByteCodes.Entities.DirtBlock)
		{
			#region Entry Law checks

			// Tile
			var entryLaw = EntryLaws.Laws.GetValueOrDefault(destinationTile.EntityID);
			if (entryLaw is null)
			{
				GD.Print($"Entry law for tile {destinationTile.MapObjectName} not found.");
			}
			else
			{
				if (false == entryLaw.CanBlockEnter(direction))
                {
                    FocusCreatureLog($"No, it cannot enter a {destinationTile.MapObjectName} from that direction.");
                    return false;
				}
			}

			// Item
			if (destinationItem is not null)
			{
				entryLaw = EntryLaws.Laws.GetValueOrDefault(destinationItem.EntityID);
				if (entryLaw is null)
				{
					GD.Print($"Entry law for item {destinationItem.MapObjectName} not found.");
				}
				else
				{
					if (false == entryLaw.CanBlockEnter(direction))
                    {
                        FocusCreatureLog($"No, a {destinationItem.MapObjectName} is there.");
                        return false;
					}
				}
			}

			// Creature
			if (destinationCreature is not null)
			{
				entryLaw = EntryLaws.Laws.GetValueOrDefault(destinationCreature.EntityID);
				if (entryLaw is null)
				{
					GD.Print($"Entry law for creature {destinationCreature.MapObjectName} not found.");
				}
				else
				{
					if (false == entryLaw.CanBlockEnter(direction))
                    {
                        FocusCreatureLog($"No, a {destinationCreature.MapObjectName} is there.");
                        return false;
					}
				}
			}

            #endregion

            if (destinationCreature is not null)
            {
                return (destinationCreature is Player2 || destinationCreature is RedBombCreature2);
            }
        }
		else
		{
			#region Entry Law checks

			// Tile
			var entryLaw = EntryLaws.Laws.GetValueOrDefault(destinationTile.EntityID);
			if (entryLaw is null)
			{
				GD.Print($"Entry law for tile {destinationTile.MapObjectName} not found.");
			}
			else
			{
				if (false == entryLaw.CanCreatureEnter(direction))
				{
					return false;
				}
			}

			// Item
			if(destinationItem is not null)
			{
				entryLaw = EntryLaws.Laws.GetValueOrDefault(destinationItem.EntityID);
				if (entryLaw is null)
				{
					GD.Print($"Entry law for item {destinationItem.MapObjectName} not found.");
				}
				else
				{
					if (false == entryLaw.CanCreatureEnter(direction))
					{
						return false;
					}
				}
			}

			// Creature
			if (destinationCreature is not null)
			{
				entryLaw = EntryLaws.Laws.GetValueOrDefault(destinationCreature.EntityID);
				if (entryLaw is null)
				{
					// GD.Print($"Entry law for creature {destinationCreature.MapObjectName} not found.");
				}
				else
				{
					if (false == entryLaw.CanCreatureEnter(direction))
					{
						return false;
					}
				}
			}

            #endregion

            if (destinationCreature is not null
                && (flags & CanMakeMoveFlags.CloneCantBlock) == 0)
            {
                if (destinationCreature is Player2)
                {
                    Player2 player = (Player2)destinationCreature;
                    if (false == player.IsRealPlayer)
                    {
                        return true;
                    }
                    if (player.HasItem(new HelmetItem2(Vector2I.Zero)))
                    {
                        return false;
                    }
                    return true;
                }

                return (destinationCreature is RedBombCreature2);
            }
        }

		return true;
	}


	private void HandleButtons()
	{
		for(int x = 0; x < GameData.Map.Dimensions.X; x++)
		{
			for(int y = 0; y < GameData.Map.Dimensions.Y; y++)
			{
				if(GameData.Map.Tiles2[x, y] is not ButtonTile2 button)
				{
					continue;
				}

				if(false == button.HasFloorState(FloorStateFlags.ButtonDown))
				{
					continue;
				}
				button.FloorState &= ~(FloorStateFlags.ButtonDown);
                GameData.Map.PlaySoundEffect(button.Coordinate
                    , GGConstants.SoundEffects.ButtonPressed);
                switch (button.EntityID)
				{
					case GGConstants.ByteCodes.Entities.BlueButton:
						GameData.BlueButtonPressed(new(-1, -1));
						break;

					case GGConstants.ByteCodes.Entities.GreenButton:
                        GD.Print($"{MapObjectName} is pressing the green button 2");
                        GameData.GreenButtonPressed(button.Coordinate);
						break;

					case GGConstants.ByteCodes.Entities.RedButton:
						GameData.RedButtonPressed(button.Coordinate);
						break;

					case GGConstants.ByteCodes.Entities.BrownButton:
						GameData.BrownButtonPressed(button.Coordinate);
						break;

					default:
                        GalaxyGauntlet.Common.GGLogger.LogToFile($"Fooey! Tile {button.MapObjectName} (0x{button.EntityID:X2}) is not a button!");
						break;
				}
			}
		}
	}


	private void ResetButtons()
	{
		for(int x = 0; x < GameData.Map.Dimensions.X; x++)
		{
			for(int y = 0; y < GameData.Map.Dimensions.Y; y++)
			{
				var tile = GameData.Map.GetTile2(new(x, y));
				if(tile is not ButtonTile2)
				{
					continue;
				}

				tile.FloorState &= ~(FloorStateFlags.ButtonDown);
			}
		}
	}


	public bool HasState(int state)
	{
		return (CreatureState & state) != 0;
	}


	public void SetCoordinateAndOrientation(Vector2I newCoordinate)
	{
		var oldCoordinate = Coordinate.Clone();
		if(false == SetCoordinate(newCoordinate))
		{
			return;
		}
		var direction = newCoordinate - oldCoordinate;
		SetOrientation(direction);
	}


	public bool SetCoordinate(Vector2I newCoordinate)
	{
		if(Coordinate == newCoordinate)
		{
			return false;
		}

		// Update creature position
		GameData.Map.RemoveCreature(Coordinate);
		Coordinate = newCoordinate;
		GameData.Map.Creatures2[newCoordinate.X, newCoordinate.Y] = this;
		if (IsPlayer)
		{
			GameData.Level.PlayerCoordinate = newCoordinate;
		}
		return true;
	}


	public void SetOrientation(Vector2I direction)
	{
		if (direction == new Vector2I(0, -1))
		{
			Orientation = EntityOrientation.North;
		}
		if (direction == new Vector2I(0, 1))
		{
			Orientation = EntityOrientation.South;
		}
		if (direction == new Vector2I(1, 0))
		{
			Orientation = EntityOrientation.East;
		}
		if (direction == new Vector2I(-1, 0))
		{
			Orientation = EntityOrientation.West;
		}
	}


	private Vector2I BlueTeleportCreature(Vector2I searchStart)
	{
		var checkPosition = searchStart;
		var originalCoordinate = Coordinate.Clone();
		var originalOrientation = Orientation;
		while(true)
		{
			checkPosition -= new Vector2I(1, 0);
			if(checkPosition.X < 0)
			{
				// Check position has left the minimum X bound.
				// Wrap to the rightmost cell on the row above.
				checkPosition.X = GameData.Map.Dimensions.X - 1;
				checkPosition.Y--;
				if(checkPosition.Y < 0)
				{
					// Check position has left the minimum Y bound.
					// Reset to the bottom right corner of the map.
					checkPosition = GameData.Map.Dimensions - Vector2I.One;
				}
			}
			if(checkPosition == searchStart)
			{
				GD.Print("Teleport search has wrapped around to start");
				break;
			}

			var mapTile = GameData.Map.GetTile2(checkPosition);
			if(mapTile is not BlueTeleporterTile2)
			{
				continue;
			}
			GD.Print($"Teleporter found at {checkPosition}");
			SetCoordinate(checkPosition);
			int flags = CanMakeMoveFlags.NoLeaveCheck
				| CanMakeMoveFlags.NoExposeWalls
				| CanMakeMoveFlags.NoDeferButtons
				| CanMakeMoveFlags.NoFireCheck
				| CanMakeMoveFlags.TeleportPush;
			bool canMakeMove = CanMakeMove(Forward, flags);
			if(canMakeMove)
			{
				GD.Print("Move attempt succeeded");
				break;
			}

			Orientation = originalOrientation;
			GD.Print("Move attempt failed");
		}
		return checkPosition;
	}

	#endregion 


	#region Orientation Methods

	public EntityOrientation Right()
	{
		return Orientation switch
		{
			EntityOrientation.North => EntityOrientation.East,
			EntityOrientation.East => EntityOrientation.South,
			EntityOrientation.South => EntityOrientation.West,
			EntityOrientation.West => EntityOrientation.North,
			_ => EntityOrientation.North
		};
	}


	public void TurnRight()
	{
		Orientation = Right();
	}


	public void TurnLeft()
	{
		Orientation = Left();
	}


	public void AboutFace()
	{
		Orientation = Back();
	}


	public EntityOrientation Left()
	{
		return Orientation switch
		{
			EntityOrientation.North => EntityOrientation.West,
			EntityOrientation.East => EntityOrientation.North,
			EntityOrientation.South => EntityOrientation.East,
			EntityOrientation.West => EntityOrientation.South,
			_ => EntityOrientation.North
		};
	}


	public EntityOrientation Back()
	{
		return Orientation switch
		{
			EntityOrientation.North => EntityOrientation.South,
			EntityOrientation.East => EntityOrientation.West,
			EntityOrientation.South => EntityOrientation.North,
			EntityOrientation.West => EntityOrientation.East,
			_ => EntityOrientation.North
		};
	}

	#endregion


	#region Inventory Methods

	public void PickUpItem(MapItem2 item)
	{
		if(false == GameData.Archipelago.IsItemUnlocked(item.EntityID))
		{
			return;
		}

        Inventory.Add(item);
        GameData.Map.RemoveItem2(item.Coordinate);
		if(this is Player2 player && player.IsRealPlayer)
		{
            GameData.Level.UpdatePlayerItems(Inventory);
		}
	}


	public bool UseItem(MapItem2 item)
	{
		int index = Inventory.FindIndex(e => e.EntityID == item.EntityID);
		if(index == -1)
		{
			return false;
		}

		Inventory.RemoveAt(index);
		return true;
	}


	public bool HasItem(MapItem2 item)
	{
		return Inventory.FindIndex(e => e.EntityID == item.EntityID) > -1;
	}


	public void StealKeys()
	{
		if (UseItem(new BribeItem2(Vector2I.Zero)))
		{
			return;
		}

		List<MapItem2> newInventory = [];
		foreach(var item in Inventory)
		{
			if(item is not KeyItem2)
			{
				newInventory.Add(item);
			}
		}
		Inventory = newInventory;
        GameData.Level.UpdatePlayerItems(Inventory);
    }


	public void StealTools()
	{
		if(UseItem(new BribeItem2(Vector2I.Zero)))
		{
			return;
		}

		List<MapItem2> newInventory = [];
		foreach (var item in Inventory)
		{
			if (item is KeyItem2)
			{
				newInventory.Add(item);
			}
		}
		Inventory = newInventory;
		GameData.Level.UpdatePlayerItems(Inventory);
	}

	#endregion


	private void FocusCreatureLog(string message)
	{
		if(CreatureOfFocus != CreatureID)
		{
			return;
		}

        message = $"Creature {CreatureID}: {message}";
        GD.Print(message);
        GGLogger.DebugLogToFile(message);
    }
}
