public partial class LynxBugCreature2(Vector2I coordinate) : MapLynxCreature2(coordinate)
{
	public override string MapObjectName => "Bug";

	public override int EntityID => GGConstants.ByteCodes.Entities.Bug;
}
