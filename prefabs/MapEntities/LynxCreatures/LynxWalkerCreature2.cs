using GalaxyGauntlet.scripts;

public partial class LynxWalkerCreature2(Vector2I coordinate) : MapLynxCreature2(coordinate)
{
	public override string MapObjectName => "Walker";

	public override int EntityID => GGConstants.ByteCodes.Entities.Walker;

	public override int SpriteFrameIndex => GGConstants.SpriteFrameIndexes.Walker;


    public override void _Process(double delta)
    {
        base._Process(delta);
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
