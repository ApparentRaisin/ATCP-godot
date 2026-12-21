using Godot;
using Godot.Collections;
using System;

[Tool]
public partial class AnimatedNode : MeshInstance3D
{
	[Export] AnimationPlayer thisAnimationPlayer;
	[Export] RigidBody3D thisRigid;
	[Export] Node3D thisParent;

	SceneData currentScene;

	int animatedRefrence;

	Transform3D[] thisTransforms = new Transform3D[128];
	
	public ShaderMaterial material;
    public override void _Ready()
    {
		GameControl.instance.OnGameStateChanged += OnChangeState;

		if(animatedRefrence == -1)
			QueueFree();
		
		material = (ShaderMaterial)this.GetSurfaceOverrideMaterial(0).Duplicate(true);
		this.SetSurfaceOverrideMaterial(0, material);
		PaintingController.instance.paintingMaterials.Add(material);
		material.SetShaderParameter("_CapturedTransforms", new Array<Transform3D>(thisTransforms));

    }

	public void SetTransforms()
	{
		for(int i = 0; i < 128; i ++)
		{
			thisTransforms[i] = PaintingController.instance.animatedTransforms[i * 80 + animatedRefrence];
		}
		material.SetShaderParameter("_CapturedTransforms", new Array<Transform3D>(thisTransforms));
	}
    public override void _EnterTree()
    {
		try 
		{
			SceneData parent = thisParent.GetParent<SceneData>();
			if(currentScene != parent)
			{
				if(currentScene != null)
				{
					currentScene.RemoveFromArray(this);
					animatedRefrence = -1;
				}
				currentScene = parent;
				animatedRefrence = currentScene.AddToArray(this);
			}
		}
		catch
		{
			GD.Print("Will not be tracked!");
			if(currentScene != null)
			{
				currentScene.RemoveFromArray(this);
			}
			currentScene = null;
			animatedRefrence = -1;
		}
        
    }

	bool isPlaying;
	void OnChangeState()
	{
		if(GameControl.instance.currentGameState == GameState.playing)
		{
			isPlaying = true;
			thisAnimationPlayer?.Play();
			thisRigid?.Freeze = false;
		}
		else if(isPlaying)
		{
			isPlaying = false;
			
			//collect and pause animated here
		}

		
	}

	public Transform3D CollectTransform()
	{
		thisAnimationPlayer?.Pause();
		thisRigid?.Freeze = true;
		Transform3D tempTrans = new Transform3D();
		tempTrans.Basis = this.GlobalTransform.Basis;
		tempTrans.Origin = this.GlobalTransform.Origin;
		return tempTrans;

	}
}
