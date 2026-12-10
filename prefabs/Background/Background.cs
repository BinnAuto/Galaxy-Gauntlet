using GalaxyGauntlet.scripts;

public partial class Background : Node2D
{
	public override void _Ready()
	{
		var sprite = (Sprite2D)GetNode("Sprite");
		sprite.Texture = GameData.CustomContent.BackgroundTexture;
	}
}
