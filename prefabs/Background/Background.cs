using GalaxyGauntlet.scripts;

public partial class Background : Node2D
{
	[Export]
	private Sprite2D Sprite;

	public override void _Ready()
	{
		try
		{
			GGLogger.DebugLogToFile($"Readying {nameof(Background)} prefab...");
			Sprite.Texture = GameData.CustomContent.BackgroundTexture;
			GGLogger.DebugLogToFile($"Successfully readied {nameof(Background)} prefab.");
        }
        catch (Exception error)
        {
            GGLogger.LogException($"Error occurred while readying {nameof(Background)} prefab", error);
        }
    }
}
