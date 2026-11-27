using Godot;
using System;

public partial class MouseController : TextureRect
{
	[Export] Texture2D point, click, handOpen, handClosed, paintBursh, magHand;

	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		foreach(Node node in GetTree().GetNodesInGroup("Buttons"))
		{
			if(node is BaseButton button)
			{
				button.MouseEntered += MouseEnter;
				button.MouseExited += MouseExit;
			}

			if(node is LineEdit line)
			{
				line.MouseEntered += MouseEnter;
				line.MouseExited += MouseExit;
			}
		}
		
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Vector2I mousePos = (Vector2I)GetViewport().GetMousePosition();

		Position = mousePos;

		Visible = Input.MouseMode == Input.MouseModeEnum.Hidden;

		if (overButton)
		{
			Texture = point;
			if (Input.IsActionPressed("LeftClick"))
			{
				Texture = click;
			}
		}
		else
		{
			if(GameControl.instance.currentGameState == GameState.painting)
			{
				Texture = paintBursh;
			}
			else if(GameControl.instance.currentGameState == GameState.zoom)
			{
				Texture = magHand;
			}
			else
			{
				Texture = handOpen;
				if (Input.IsActionPressed("MiddleClick"))
				{
					Texture = handClosed;
				}
			}			
		}
	}

	bool overButton;

	public void MouseEnter()
	{
		overButton = true;
		Tween tween = this.CreateTween();
		tween.SetTrans(Tween.TransitionType.Spring);
		tween.SetEase(Tween.EaseType.In);
		tween.TweenProperty(this,"scale", new Vector2(0.09f,0.09f), 0.1f);
		tween.TweenProperty(this,"scale", new Vector2(0.08f,0.08f), 0.1f);
	}

	public void MouseExit()
	{
		overButton = false;
	}

}
