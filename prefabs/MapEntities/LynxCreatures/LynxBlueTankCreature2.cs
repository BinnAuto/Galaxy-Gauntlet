public partial class LynxBlueTankCreature2(Vector2I coordinate) : MapLynxCreature2(coordinate)
{
	public override string MapObjectName => "Blue Tank";

	public override int EntityID => GGConstants.ByteCodes.Entities.BlueTank;
}
