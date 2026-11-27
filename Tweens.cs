using Godot;
using System;
using System.Collections.Generic;
public class Tweens
{
	static List<Control> controlsTweening = new List<Control>();
    public static void Bounce(SceneTree sceneTree, Control thisControl)
	{
		if (!controlsTweening.Contains(thisControl))
		{
			Tween tween = thisControl.CreateTween();
			Vector2 startSize = thisControl.Scale;
			tween.SetEase(Tween.EaseType.In);
			tween.TweenProperty(thisControl, "scale", startSize * new Vector2(0.8f,1.2f), 0.1f);
			tween.SetEase(Tween.EaseType.Out);
			tween.TweenProperty(thisControl, "scale", startSize, 0.1f);
			controlsTweening.Add(thisControl);
			tween.Finished += () => RemoveControl(thisControl);
		}		
	}

	static void RemoveControl(Control toRemove)
	{
		controlsTweening.Remove(toRemove);
	}
}
