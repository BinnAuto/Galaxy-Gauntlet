using GalaxyGauntlet.scripts;

public partial class BlueTeleporterTile2(Vector2I coordinate) : ButtonTile2(coordinate)
{
	public override string MapObjectName => "Blue Teleporter";

	public override int EntityID => GGConstants.ByteCodes.Entities.BlueTeleporter;

	public override int SpriteFrameIndex => GGConstants.SpriteFrameIndexes.BlueTeleporter;

    protected override bool SpriteDisplayOverridden => true;


    public override void _Ready()
    {
        base._Ready();
        if (false == Sprite.SpriteFrames.HasAnimation("blue_teleport")) // ???
        {
            Sprite.SpriteFrames.AddAnimation("blue_teleport");
        }
        for (int i = 0; i < 4; i++)
        {
            var texture = GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.BlueTeleporter + i);
            Sprite.SpriteFrames.AddFrame("blue_teleport", texture, 1);
        }
        Sprite.SpriteFrames.SetAnimationLoop("blue_teleport", true);
        Sprite.SpriteFrames.SetAnimationSpeed("blue_teleport", 8);
        Sprite.Play("blue_teleport", 1);
    }
}
