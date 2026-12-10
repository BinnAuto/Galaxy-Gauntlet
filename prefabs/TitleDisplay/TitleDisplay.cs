using GalaxyGauntlet.scripts;

public partial class TitleDisplay : Node2D
{
	public override void _Ready()
	{
		var sprite = (Sprite2D)GetNode("Sprite");
		sprite.Texture = GameData.CustomContent.TitleTexture;
	}
}
