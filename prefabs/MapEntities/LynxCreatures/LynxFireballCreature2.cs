public partial class LynxFireballCreature2(Vector2I coordinate) : MapLynxCreature2(coordinate)
{
	public override string MapObjectName => "Fireball";

	public override int EntityID => GGConstants.ByteCodes.Entities.Fireball;
}
