using GalaxyGauntlet.scripts;

public partial class LynxPlayer2(bool isRealPlayer, Vector2I coordinate) : MapLynxCreature2(coordinate)
{
	#region Global Player Properties

	/// <summary>
	/// Is the player currently pushing up against a solid wall?
	/// </summary>
	public static bool ChipPushing = false;

	public static int PutWall = -1;

	public static Vector2I ChipToPosition = -Vector2I.One;

	public static MapLynxCreature2? ChipToCreature = null;

	/// <summary>
	/// Is the player currently stuck? (What does this mean?)
	/// </summary>
	public static bool IsStuck = false;

	#endregion

	public override string MapObjectName => "Player";

	public override int EntityID => GGConstants.ByteCodes.Entities.Player;

	public override int SpriteFrameIndex
	{
		get
		{
			if(GameData.GameMode != GameMode.Archipelago)
			{
				return Orientation switch
				{
					EntityOrientation.North => GGConstants.SpriteFrameIndexes.Player_N,
					EntityOrientation.East => GGConstants.SpriteFrameIndexes.Player_E,
					EntityOrientation.South => GGConstants.SpriteFrameIndexes.Player_S,
					EntityOrientation.West => GGConstants.SpriteFrameIndexes.Player_W,
					_ => GGConstants.SpriteFrameIndexes.DebugSprite
				};
            }

			switch(GameData.Archipelago.PlayerSpriteIndex)
			{
				case GGConstants.Archipelago.PlayerSpriteIndexes.Chip:
                    return Orientation switch
                    {
                        EntityOrientation.North => GGConstants.SpriteFrameIndexes.Player_N,
                        EntityOrientation.East => GGConstants.SpriteFrameIndexes.Player_E,
                        EntityOrientation.South => GGConstants.SpriteFrameIndexes.Player_S,
                        EntityOrientation.West => GGConstants.SpriteFrameIndexes.Player_W,
                        _ => GGConstants.SpriteFrameIndexes.DebugSprite
                    };

				case GGConstants.Archipelago.PlayerSpriteIndexes.Teeth:
					return Orientation switch
					{
						EntityOrientation.North => GGConstants.SpriteFrameIndexes.Teeth_N,
						EntityOrientation.East => GGConstants.SpriteFrameIndexes.Teeth_E,
						EntityOrientation.South => GGConstants.SpriteFrameIndexes.Teeth_N,
						EntityOrientation.West => GGConstants.SpriteFrameIndexes.Teeth_W,
						_ => GGConstants.SpriteFrameIndexes.DebugSprite
					};

                case GGConstants.Archipelago.PlayerSpriteIndexes.BlueTank:
                    return Orientation switch
                    {
                        EntityOrientation.North => GGConstants.SpriteFrameIndexes.BlueTank_N,
                        EntityOrientation.East => GGConstants.SpriteFrameIndexes.BlueTank_E,
                        EntityOrientation.South => GGConstants.SpriteFrameIndexes.BlueTank_S,
                        EntityOrientation.West => GGConstants.SpriteFrameIndexes.BlueTank_W,
                        _ => GGConstants.SpriteFrameIndexes.DebugSprite
                    };

                case GGConstants.Archipelago.PlayerSpriteIndexes.Glider:
                    return Orientation switch
                    {
                        EntityOrientation.North => GGConstants.SpriteFrameIndexes.Glider_N,
                        EntityOrientation.East => GGConstants.SpriteFrameIndexes.Glider_E,
                        EntityOrientation.South => GGConstants.SpriteFrameIndexes.Glider_S,
                        EntityOrientation.West => GGConstants.SpriteFrameIndexes.Glider_W,
                        _ => GGConstants.SpriteFrameIndexes.DebugSprite
                    };

                case GGConstants.Archipelago.PlayerSpriteIndexes.Bug:
                    return Orientation switch
                    {
                        EntityOrientation.North => GGConstants.SpriteFrameIndexes.Bug_N,
                        EntityOrientation.East => GGConstants.SpriteFrameIndexes.Bug_E,
                        EntityOrientation.South => GGConstants.SpriteFrameIndexes.Bug_S,
                        EntityOrientation.West => GGConstants.SpriteFrameIndexes.Bug_W,
                        _ => GGConstants.SpriteFrameIndexes.DebugSprite
                    };

                case GGConstants.Archipelago.PlayerSpriteIndexes.Paramecium:
                    return Orientation switch
                    {
                        EntityOrientation.North => GGConstants.SpriteFrameIndexes.Paramecium_N,
                        EntityOrientation.East => GGConstants.SpriteFrameIndexes.Paramecium_E,
                        EntityOrientation.South => GGConstants.SpriteFrameIndexes.Paramecium_S,
                        EntityOrientation.West => GGConstants.SpriteFrameIndexes.Paramecium_W,
                        _ => GGConstants.SpriteFrameIndexes.DebugSprite
                    };

                case GGConstants.Archipelago.PlayerSpriteIndexes.Fireball:
                    return Orientation switch
                    {
                        EntityOrientation.North => GGConstants.SpriteFrameIndexes.Fireball_N,
                        EntityOrientation.East => GGConstants.SpriteFrameIndexes.Fireball_E,
                        EntityOrientation.South => GGConstants.SpriteFrameIndexes.Fireball_S,
                        EntityOrientation.West => GGConstants.SpriteFrameIndexes.Fireball_W,
                        _ => GGConstants.SpriteFrameIndexes.DebugSprite
                    };

                case GGConstants.Archipelago.PlayerSpriteIndexes.Walker:
					return GGConstants.SpriteFrameIndexes.Walker;

				default:
                    return Orientation switch
                    {
                        EntityOrientation.North => GGConstants.SpriteFrameIndexes.Player_N,
                        EntityOrientation.East => GGConstants.SpriteFrameIndexes.Player_E,
                        EntityOrientation.South => GGConstants.SpriteFrameIndexes.Player_S,
                        EntityOrientation.West => GGConstants.SpriteFrameIndexes.Player_W,
                        _ => GGConstants.SpriteFrameIndexes.DebugSprite
                    };
            }
		}
	}

	public bool CouldntMove = false;


	public bool PlayerIsStuck = false;

	public readonly bool IsRealPlayer = isRealPlayer;


	#region Godot Overrides

	public override void _Ready()
	{
		base._Ready();
		ZIndex = GGConstants.ZIndexes.Player;
        if (IsRealPlayer)
        {
            GGLogger.DebugLogToFile("Adding audio listener to player...");
            AudioListener2D listener = new();
            listener.MakeCurrent();
            AddChild(listener);
        }
    }


	public override void _Process(double delta)
	{
		base._Process(delta);
		if (IsThePlayer 
			&& GameData.Level.ProcessMobs 
			&& GameData.Archipelago.PendingItems.Count > 0)
		{
			Inventory.AddRange(GameData.Archipelago.PendingItems);
			GameData.Archipelago.PendingItems.Clear();
			GameData.Level.UpdatePlayerItems(Inventory);
		}
		if(GameData.Archipelago.PlayerSpriteIndex == GGConstants.Archipelago.PlayerSpriteIndexes.Walker)
        {
            Sprite.RotationDegrees = Orientation switch
            {
                EntityOrientation.East => 0,
                EntityOrientation.South => 90,
                EntityOrientation.West => 180,
                EntityOrientation.North => 270,
                _ => 0
            };
        }
	}

	#endregion


	public void CheckMovingTo()
	{
		Global.AssertEqual(true, IsRealPlayer, "Uh oh! We don't care about CheckMovingTo on non-players!");
		Vector2I direction = TDir;
		bool isDiagonal = (direction.X != 0 && direction.Y != 0);
		if(direction == Vector2I.Zero || isDiagonal)
		{
			ChipToPosition = -Vector2I.One;
			ChipToCreature = null;
			return;
		}

		ChipToPosition = Coordinate + direction;
		ChipToCreature = null;
	}
}
