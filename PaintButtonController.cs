using Godot;
using System;

public partial class PaintButtonController : Control
{
	[Export] PaintButton[] colorButtons;
	// Called when the node enters the scene tree for the first time.
	public void UpdateButtons(int dir)
	{
		foreach(PaintButton b in colorButtons)
		{
			b.yValue += dir;
			b.yValue = b.yValue % 16;
			b.yValue = b.yValue < 0 ? 15 : b.yValue;
		}
	}
}
