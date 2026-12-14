using GalaxyGauntlet.scripts;

public partial class GreenTeleporterTile2(Vector2I coordinate) : ButtonTile2(coordinate)
{
	public override string MapObjectName => "Green Teleporter";

	public override int EntityID => GGConstants.ByteCodes.Entities.GreenTeleporter;

	public override int SpriteFrameIndex => GGConstants.SpriteFrameIndexes.GreenTeleporter;

    protected override bool SpriteDisplayOverridden => true;


    public override void _Ready()
    {
        base._Ready();
        if (false == Sprite.SpriteFrames.HasAnimation("green_teleport")) // ???
        {
            Sprite.SpriteFrames.AddAnimation("green_teleport");
        }
        for (int i = 0; i < 4; i++)
        {
            var texture = GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.GreenTeleporter + i);
            Sprite.SpriteFrames.AddFrame("green_teleport", texture, 1);
        }
        Sprite.SpriteFrames.SetAnimationLoop("green_teleport", true);
        Sprite.SpriteFrames.SetAnimationSpeed("green_teleport", 8);
        Sprite.Play("green_teleport", 1);
    }
}
