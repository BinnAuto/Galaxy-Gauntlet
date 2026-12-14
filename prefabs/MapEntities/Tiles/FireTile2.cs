using GalaxyGauntlet.scripts;

public partial class FireTile2(Vector2I coordinate) : MapTile2(coordinate)
{
	public override string MapObjectName => "Fire";

	public override int EntityID => GGConstants.ByteCodes.Entities.Fire;

	public override int SpriteFrameIndex => GGConstants.SpriteFrameIndexes.Fire;

    protected override bool SpriteDisplayOverridden => true;


    public override void _Ready()
    {
        base._Ready();
        if (false == Sprite.SpriteFrames.HasAnimation("fire")) // ???
        {
            Sprite.SpriteFrames.AddAnimation("fire");
        }
        for (int i = 0; i < 4; i++)
        {
            var texture = GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Fire + i);
            Sprite.SpriteFrames.AddFrame("fire", texture, 1);
        }
        Sprite.SpriteFrames.SetAnimationLoop("fire", true);
        Sprite.SpriteFrames.SetAnimationSpeed("fire", 4);
        Sprite.Play("fire", 1);
    }
}
