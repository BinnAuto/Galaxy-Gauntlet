using GalaxyGauntlet.scripts;

public partial class WaterTile2(Vector2I coordinate) : MapTile2(coordinate)
{
	public override string MapObjectName => "Water";

	public override int EntityID => GGConstants.ByteCodes.Entities.Water;

	public override int SpriteFrameIndex => GGConstants.SpriteFrameIndexes.Water;

    protected override bool SpriteDisplayOverridden => true;


    public override void _Ready()
    {
        base._Ready();
        if(false == Sprite.SpriteFrames.HasAnimation("water")) // ???
        {
            Sprite.SpriteFrames.AddAnimation("water");
        }
        for(int i = 0; i < 4; i++)
        {
            var texture = GameData.CustomContent.SpriteFrames.GetFrameTexture("default", GGConstants.SpriteFrameIndexes.Water + i);
            Sprite.SpriteFrames.AddFrame("water", texture, 1);
        }
        Sprite.SpriteFrames.SetAnimationLoop("water", true);
        Sprite.SpriteFrames.SetAnimationSpeed("water", 8);
        Sprite.Play("water", 1);
    }
}
