public partial class MapItem2(Vector2I coordinate) : MapObject2(coordinate)
{
	public override bool RequiresLowerLayerTile => true;


    public override void _Ready()
    {
        try
        {
            GGLogger.DebugLogToFile($"Readying {nameof(MapItem2)} prefab... ({MapObjectName} at {Coordinate})");
            base._Ready();
            ZIndex = GGConstants.ZIndexes.Item;
            GGLogger.DebugLogToFile($"Successfully readied {nameof(MapItem2)}. ({MapObjectName} at {Coordinate})");
        }
        catch (Exception error)
        {
            GGLogger.LogException($"Error occurred while readying {nameof(MapItem2)} prefab", error);
        }
    }
}
