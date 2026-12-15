public partial class LynxParameciumCreature2(Vector2I coordinate) : MapLynxCreature2(coordinate)
{
	public override string MapObjectName => "Paramecium";

	public override int EntityID => GGConstants.ByteCodes.Entities.Paramecium;
}
