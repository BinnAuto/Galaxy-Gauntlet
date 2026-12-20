using GalaxyGauntlet.scripts;

public partial class TitleDisplay : Node2D
{
	[Export]
	private Sprite2D Sprite;

	public override void _Ready()
	{
		Sprite.Texture = GameData.CustomContent.TitleTexture;
	}
}
