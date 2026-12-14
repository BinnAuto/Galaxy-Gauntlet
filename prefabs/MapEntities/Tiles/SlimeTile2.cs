using GalaxyGauntlet.scripts;

public partial class SlimeTile2(Vector2I coordinate) : ButtonTile2(coordinate)
{
	public override string MapObjectName => "Slime";

	public override int EntityID => GGConstants.ByteCodes.Entities.Slime;

	public override int SpriteFrameIndex => GGConstants.SpriteFrameIndexes.Slime;


    public override void _Ready()
    {
        base._Ready();
        if (false == Sprite.SpriteFrames.HasAnimation("slime")) // ???
        {
            Sprite.SpriteFrames.AddAnimation("slime");
        }
        for (int i = 0; i < 8; i++)
        {
            var texture = GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Slime + i);
            Sprite.SpriteFrames.AddFrame("slime", texture, 1);
        }
        Sprite.SpriteFrames.SetAnimationLoop("slime", true);
        Sprite.SpriteFrames.SetAnimationSpeed("slime", 8);
        Sprite.Play("slime", 1);
    }
}
