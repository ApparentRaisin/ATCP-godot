using Godot;
using System;

public partial class MagButton : TextureButton
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		MouseEntered += () => Tweens.Bounce(GetTree(), this);
		ButtonDown += ButtonPress;
	}

	void ButtonPress()
	{
		GameControl.instance.currentGameState = GameState.zoom;
	}
}
