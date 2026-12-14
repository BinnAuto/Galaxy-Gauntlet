using GalaxyGauntlet.scripts;

public partial class ExitTile2(Vector2I coordinate) : MapTile2(coordinate)
{
	public override string MapObjectName => "Exit";

	public override int EntityID => GGConstants.ByteCodes.Entities.Exit;

	public override int SpriteFrameIndex => GGConstants.SpriteFrameIndexes.Exit;

    protected override bool SpriteDisplayOverridden => true;


    public override void _Ready()
    {
        base._Ready();
        if (false == Sprite.SpriteFrames.HasAnimation("exit")) // ???
        {
            Sprite.SpriteFrames.AddAnimation("exit");
        }
        for (int i = 0; i < 4; i++)
        {
            var texture = GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Exit + i);
            Sprite.SpriteFrames.AddFrame("exit", texture, 1);
        }
        Sprite.SpriteFrames.SetAnimationLoop("exit", true);
        Sprite.SpriteFrames.SetAnimationSpeed("exit", 8);
        Sprite.Play("exit", 1);
    }
}
