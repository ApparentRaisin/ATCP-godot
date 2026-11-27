using Godot;
using System;

public partial class ZoomCanvas : CanvasLayer
{
	ShaderMaterial zoomMaterial;
	[Export] Control zoomBox;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		zoomMaterial = GetChild<ColorRect>(0).Material as ShaderMaterial;
		zoomMaterial.SetShaderParameter("_Zoom", PaintingController.instance.zoomAmount);
		zoomMaterial.SetShaderParameter("_Position", PaintingController.instance.zoomPosition);
		PaintingController.instance.OnZoomChange += UpdateZoom;
	}

	void UpdateZoom(bool doTween)
	{
		GD.Print("update");
		float zoomV = (float)zoomMaterial.GetShaderParameter("_Zoom").AsDouble();
		Vector2 zoomP = zoomMaterial.GetShaderParameter("_Position").AsVector2();
		GD.Print(zoomP);
		if (doTween)
		{
			Tween tween = CreateTween();
			tween.SetTrans(Tween.TransitionType.Linear);
			tween.SetEase(Tween.EaseType.Out);
			tween.TweenMethod(Callable.From<float>(ZoomTween), zoomV, PaintingController.instance.zoomAmount, 10f);
			tween.SetTrans(Tween.TransitionType.Linear);
			tween.Parallel().TweenMethod(Callable.From<Vector2>(PositionTween), zoomP, PaintingController.instance.zoomPosition, 10f);
		}
		else
		{
			zoomMaterial.SetShaderParameter("_Zoom", PaintingController.instance.zoomAmount);
			zoomMaterial.SetShaderParameter("_Position", PaintingController.instance.zoomPosition);
		}
		
	}

	void ZoomTween(float zoomValue)
	{
		zoomMaterial.SetShaderParameter("_Zoom", zoomValue);
	}

	void PositionTween(Vector2 zoomPosition)
	{
		zoomMaterial.SetShaderParameter("_Position", zoomPosition);
	}


	Vector2 startPos = Vector2.Zero;
    public override void _UnhandledInput(InputEvent @event)
    {
		Vector2 positonInt = GetViewport().GetMousePosition();
		
		if (Input.IsActionPressed("MiddleClick"))
		{
			
			Vector2 delta = (positonInt/ GetWindow().Size) - startPos;
			GD.Print(delta);
			PaintingController.instance.MoveWindow(delta*0.1f*-1f);
		}

		startPos = positonInt/GetWindow().Size;
    }

    public override void _Process(double delta)
	{
		zoomMaterial.SetShaderParameter("_MousePosition", GetViewport().GetMousePosition()/GetViewport().GetVisibleRect().Size);
		zoomMaterial.SetShaderParameter("_BrushTexture", PaintingController.instance.brushTexture);
		zoomMaterial.SetShaderParameter("_BrushSize", PaintingController.instance.size);
		zoomMaterial.SetShaderParameter("_Painting", GameControl.instance.currentGameState == GameState.painting ? 1f : 0f);

		zoomBox.Visible = GameControl.instance.currentGameState == GameState.zoom;

		if(GameControl.instance.currentGameState != GameState.zoom)
			return;
		
		Vector2 positonInt = GetViewport().GetMousePosition();
		
		Vector2 diff = positonInt - new Vector2((1f/(float)PaintingController.instance.zoomAmount),(1f/(float)PaintingController.instance.zoomAmount)) * (GetViewport().GetVisibleRect().Size/4);
		if(diff.X < 0)
		{
			positonInt.X = 0.25f * GetViewport().GetVisibleRect().Size.X;
		}

		if(diff.Y < 0)
		{
			positonInt.Y = 0.25f * GetViewport().GetVisibleRect().Size.Y;
		}

		diff = positonInt + new Vector2((1f/(float)PaintingController.instance.zoomAmount),(1f/(float)PaintingController.instance.zoomAmount)) * (GetViewport().GetVisibleRect().Size/4);
		
		if(diff.X > GetViewport().GetVisibleRect().Size.X)
		{
			positonInt.X = 0.75f * GetViewport().GetVisibleRect().Size.X;
		}

		if(diff.Y > GetViewport().GetVisibleRect().Size.Y)
		{
			positonInt.Y =  0.75f * GetViewport().GetVisibleRect().Size.Y;
		}

		zoomBox.Position = positonInt - zoomBox.Size/2;

		
	}


}
