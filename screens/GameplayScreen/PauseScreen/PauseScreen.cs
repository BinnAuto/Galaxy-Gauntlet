public partial class PauseScreen : Node2D
{
	#region Child Nodes

	private PauseMenu PauseMenu;

	private SettingsMenu2 SettingsMenu;

	#endregion


	#region Delegates and Events

	public delegate void OnBackHandler();

	public event OnBackHandler OnBack = () => { };

	#endregion

	private int ActiveMenuIndex;


	#region Godot Overrides

	public override void _Ready()
	{
		PauseMenu = (PauseMenu)GetNode(nameof(PauseMenu));
		PauseMenu.OnMenuChange += OnSetMenuIndex;
		PauseMenu.OnExit += _OnBack;

		SettingsMenu = (SettingsMenu2)GetNode(nameof(SettingsMenu));
		SettingsMenu.OnMenuChange += OnSetMenuIndex;
	}


	public override void _Process(double delta)
	{
		PauseMenu.Visible = (ActiveMenuIndex == GGConstants.MenuIndexes.TitleOrPauseMenu);
		SettingsMenu.Visible = (ActiveMenuIndex == GGConstants.MenuIndexes.SettingsMenu);
	}

	#endregion

	private void OnSetMenuIndex(int menuIndex)
	{
		ActiveMenuIndex = menuIndex;
		switch (ActiveMenuIndex)
		{
			case GGConstants.MenuIndexes.SettingsMenu:
				SettingsMenu._Ready();
				break;
		}
	}


	private void _OnBack()
	{
		OnBack.Invoke();
	}
}
