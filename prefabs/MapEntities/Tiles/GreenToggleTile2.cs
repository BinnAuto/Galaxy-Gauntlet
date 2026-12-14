using GalaxyGauntlet.scripts;

public partial class GreenToggleTile2(bool isWall, Vector2I coordinate) : MapTile2(coordinate)
{
	public bool IsWall { get; set; } = isWall;

	public override int EntityID => IsWall
		? GGConstants.ByteCodes.Entities.GreenToggleWall
		: GGConstants.ByteCodes.Entities.GreenToggleFloor;


	public override string MapObjectName => IsWall
		? "Green Toggle Wall"
		: "Green Toggle Floor";


	public override int SpriteFrameIndex => GGConstants.SpriteFrameIndexes.GreenToggleFloor;

    protected override bool SpriteDisplayOverridden => true;


	private AnimatedSprite2D Wall;


	public override void _Ready()
	{
		base._Ready();
		Wall = new()
		{
			SpriteFrames = GameData.CustomContent.SpriteFrames,
			TextureFilter = TextureFilterEnum.Nearest,
			Frame = GGConstants.SpriteFrameIndexes.ToggleWall,
			ZIndex = ZIndex + 1
		};
		AddChild(Wall);

        if (false == Sprite.SpriteFrames.HasAnimation("toggle_floor")) // ???
        {
            Sprite.SpriteFrames.AddAnimation("toggle_floor");
        }
        for (int i = 0; i < 4; i++)
        {
            var texture = GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.GreenToggleFloor + i);
            Sprite.SpriteFrames.AddFrame("toggle_floor", texture, 1);
        }
        Sprite.SpriteFrames.SetAnimationLoop("toggle_floor", true);
        Sprite.SpriteFrames.SetAnimationSpeed("toggle_floor", 8);
        Sprite.Play("toggle_floor", 1);

    }


	public override void _Process(double delta)
	{
		base._Process(delta);
		Wall.Visible = IsWall;
	}


	public void Toggle()
	{
		IsWall = !IsWall;
	}
}
