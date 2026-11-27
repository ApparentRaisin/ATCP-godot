using Godot;
using System;

public partial class MenuController : Control
{ 
	// Called when the node enters the scene tree for the first time.
	[Export] Vector2 onscreenPos, offscreenPos;
	
	public override void _Ready()
	{
		GameControl.instance.OnGameStateChanged += DisplayMenu;
	}

	bool menuOpen = false;
	Tween tween;
	void DisplayMenu()
	{
		if(GameControl.instance.currentGameState == GameState.mainMenu)
			return;
		
		if(GameControl.instance.currentGameState == GameState.playing && menuOpen == true)
		{
			if(tween != null)
				tween.Kill();
			
			tween = this.CreateTween();
			tween.SetTrans(Tween.TransitionType.Back);
			tween.SetEase(Tween.EaseType.In);
			tween.TweenProperty(this,"position", offscreenPos, 0.4f);
			//tween.Free();

			menuOpen = false;
		}
		else if(GameControl.instance.currentGameState != GameState.playing && menuOpen == false)
		{
			Tween sub = GetTree().CreateTween();
			sub.Stop();
			sub.SetTrans(Tween.TransitionType.Spring);
			sub.SetEase(Tween.EaseType.In);
			sub.TweenProperty(this,"rotation", 0.02, 0.15f);
			sub.SetTrans(Tween.TransitionType.Spring);
			sub.SetEase(Tween.EaseType.In);
			sub.TweenProperty(this,"rotation", -0.02, 0.15f);
			sub.SetTrans(Tween.TransitionType.Spring);
			sub.SetEase(Tween.EaseType.In);
			sub.TweenProperty(this,"rotation", 0.0, 0.1f);

			if(tween != null)
				tween.Kill();

			tween = this.CreateTween();
			tween.SetTrans(Tween.TransitionType.Bounce);
			tween.SetEase(Tween.EaseType.Out);
			tween.TweenProperty(this,"position", onscreenPos, 0.4f);
			tween.SetParallel();
			SubtweenTweener s = tween.TweenSubtween(sub);
			//s.SetDelay(0.1f);
			
			menuOpen = true;
			//tween.Free();
		}
	}
}
