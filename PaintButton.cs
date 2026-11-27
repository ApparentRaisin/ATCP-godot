using Godot;
using System;

[Tool]
public partial class PaintButton : TextureButton
{
	int x,y;

	[Export(PropertyHint.Range, "0,15")]
	public int xValue
	{
		get => x;
		set
		{
			x = value;
			SetColor(x,y);
		}
	}
	[Export(PropertyHint.Range, "0,15")]
	public int yValue
	{
		get => y;
		set
		{
			y = value;
			SetColor(x,y);
		}
	}


	Tween tween;

	Vector2 startSize;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ButtonDown += OnPress;
		MouseEntered += () => Tweens.Bounce(GetTree(), this);

		startSize = Scale;
		
		
	}

	public void SetColor(int x, int y)
	{
		GD.Print((y * 15) + x);
		if(PaintingController.instance != null)
		{
			GetChild<TextureRect>(0).Modulate = PaintingController.instance.GetColorFromLookup(x,y);
		}
		
		
	}

	void OnPress()
	{
		GD.Print((y * 15) + x);
		PaintingController.instance.color = (y * 15) + x;
		GameControl.instance.currentGameState = GameState.painting;
	}

	
}

