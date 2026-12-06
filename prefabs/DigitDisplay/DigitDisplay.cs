using GalaxyGauntlet.scripts;

public partial class DigitDisplay : Node2D
{
	#region Child Nodes
	
	private AnimatedSprite2D[] Digits = new AnimatedSprite2D[3];
	
	#endregion
	
	public int? CurrentValue { get; private set; } = null;
		
	#region Godot Overrides
	
	public override void _Ready()
	{
		try
		{
			GGLogger.DebugLogToFile($"Readying {nameof(DigitDisplay)} prefab...");
			Digits[0] = (AnimatedSprite2D)GetNode("Hundreds");
			Digits[0].SpriteFrames = GameData.CustomContent.SpriteFrames;
			Digits[0].Animation = "digits";

			Digits[1] = (AnimatedSprite2D)GetNode("Tens");
            Digits[1].SpriteFrames = GameData.CustomContent.SpriteFrames;
            Digits[1].Animation = "digits";

            Digits[2] = (AnimatedSprite2D)GetNode("Ones");
            Digits[2].SpriteFrames = GameData.CustomContent.SpriteFrames;
            Digits[2].Animation = "digits";

            GGLogger.DebugLogToFile($"Successfully readied {nameof(DigitDisplay)} prefab.");
        }
        catch (Exception error)
        {
            GGLogger.LogException($"Error occurred while readying {nameof(DigitDisplay)} prefab", error);
        }
    }
	
	#endregion
	
	
	public void SetValue(int? value) 
	{
		if(value == CurrentValue)
		{
			return;
		}
		
		CurrentValue = value;
		Digits[0].Frame = 10;
		Digits[1].Frame = 10;
		Digits[2].Frame = 10;
		if(false == value.HasValue)
		{
			return;
		}
		
		string numberString = value.Value.ToString();
		if(value.Value >= 1000)
		{
			numberString = numberString[^3..];
		}
		numberString = ("   " + numberString)[^3..];
		
		for(int i = 0; i < numberString.Length; i++)
		{
			switch(numberString[i])
			{
				case ' ':
					Digits[i].Frame = 0;
					break;
					
				default:
					int digit = int.Parse(numberString[i].ToString());
					Digits[i].Frame = digit;
					break;
			}	
		}
	}
}
