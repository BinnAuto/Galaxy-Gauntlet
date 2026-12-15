public partial class LynxTeethCreature2(Vector2I coordinate) : MapLynxCreature2(coordinate)
{
	public override string MapObjectName => "Teeth";

	public override int EntityID => GGConstants.ByteCodes.Entities.Teeth;
}
