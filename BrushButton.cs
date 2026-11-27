using Godot;
using System;

public partial class BrushButton : TextureButton
{
	[Export] Texture2D brushTexture;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		MouseEntered += () => Tweens.Bounce(GetTree(), this);

		GetChild<TextureRect>(0).Texture = brushTexture;
		ButtonDown += ButtonPress;
	}

	void ButtonPress()
	{
		PaintingController.instance.brushTexture = brushTexture;
		GameControl.instance.SetGameState(GameState.painting);
	}
}
