public partial class LynxGliderCreature2(Vector2I coordinate) : MapLynxCreature2(coordinate)
{
	public override string MapObjectName => "Glider";

	public override int EntityID => GGConstants.ByteCodes.Entities.Glider;
}
