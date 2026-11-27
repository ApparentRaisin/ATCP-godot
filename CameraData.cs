using Godot;
using System;

public partial class CameraData : Camera3D
{
	bool isPainting;
	Transform3D currentTransform;
	Projection currentProjection;

	[Export] ViewportTexture depthCapture;
	[Export] SubViewport depthCaptureViewPort;

	[Export(PropertyHint.Range, "0,255")] public int color;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		PaintingController.instance.color = color;
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("PaintToggle"))
		{
			TogglePaintMode();
		}

		if (clicking)
		{
			if (GameControl.instance.currentGameState == GameState.painting)
			{
				PaintingController.instance.SetDepthTexture(depthCapture);
				Vector2I positonInt = (Vector2I)GetViewport().GetMousePosition();
				PaintingController.instance.Paint(positonInt);
			}
		}
	}

	bool clicking = false;
    public override void _UnhandledInput(InputEvent @event)
    {
		if (Input.IsActionJustPressed("LeftClick"))
		{
			clicking = true;
		}
		else if (Input.IsActionJustReleased("LeftClick"))
		{
			clicking = false;
		}

		if (Input.IsActionJustPressed("LeftClick"))
		{
			if(GameControl.instance.currentGameState == GameState.zoom)
			{
				Vector2 rectSize= GetViewport().GetVisibleRect().Size;
				PaintingController.instance.ChangeZoom(PaintingController.instance.zoomAmount*2, (GetViewport().GetMousePosition()/rectSize));
			}
		}

		if (Input.IsActionJustPressed("RightClick"))
		{
			if(GameControl.instance.currentGameState == GameState.zoom)
			{
				PaintingController.instance.ChangeZoom(PaintingController.instance.zoomAmount/2);
			}
		}

		if (Input.IsActionPressed("Scroll +"))
		{
			PaintingController.instance.SetSize(1);
		}

		if (Input.IsActionPressed("Scroll -"))
		{
			PaintingController.instance.SetSize(-1);
		}
        
    }

	public void TogglePaintMode()
	{
		isPainting = !isPainting;

		if (isPainting)
		{
			GameControl.instance.SetPauseState(true);
			GameControl.instance.SetGameState(GameState.paintingMenu);
			PaintingController.instance.SetCamera(0, GetCameraTransform().AffineInverse(), GetCameraProjection());
			
		}
		else
		{
			GameControl.instance.SetPauseState(false);
			GameControl.instance.SetGameState(GameState.playing);
			PaintingController.instance.SaveCameraData(0);
			PaintingController.instance.ChangeZoom(1);
		}
	}

	public void CaptureCurrentCameraData()
	{
		currentTransform = GetCameraTransform().AffineInverse();
		currentProjection = GetCameraProjection();
	}
}
