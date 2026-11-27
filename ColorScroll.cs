using Godot;
using System;

public partial class ColorScroll : TextureButton
{
	[Export] int direction = 0;
	[Export] PaintButtonController paintController;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		MouseEntered += () => Tweens.Bounce(GetTree(), this);
		ButtonDown += ButtonPress;
	}

	void ButtonPress()
	{
		paintController.UpdateButtons(direction);
	}
	
	
}
