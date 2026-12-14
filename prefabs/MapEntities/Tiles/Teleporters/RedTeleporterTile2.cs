using GalaxyGauntlet.scripts;

public partial class RedTeleporterTile2(Vector2I coordinate) : ButtonTile2(coordinate)
{
	public override string MapObjectName => "Red Teleporter";

	public override int EntityID => GGConstants.ByteCodes.Entities.RedTeleporter;

	public override int SpriteFrameIndex => GGConstants.SpriteFrameIndexes.RedTeleporter;

    protected override bool SpriteDisplayOverridden => true;


    public override void _Ready()
    {
        base._Ready();
        if (false == Sprite.SpriteFrames.HasAnimation("red_teleport")) // ???
        {
            Sprite.SpriteFrames.AddAnimation("red_teleport");
        }
        for (int i = 0; i < 4; i++)
        {
            var texture = GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.RedTeleporter + i);
            Sprite.SpriteFrames.AddFrame("red_teleport", texture, 1);
        }
        Sprite.SpriteFrames.SetAnimationLoop("red_teleport", true);
        Sprite.SpriteFrames.SetAnimationSpeed("red_teleport", 8);
        Sprite.Play("red_teleport", 1);
    }
}
