using Godot;
using Godot.Collections;
using System;

[Tool]
public partial class AnimatedNode : Node3D
{
	AnimationPlayer thisAnimationPlayer;

	SceneData currentScene;

	int animatedRefrence;

	Transform3D[] thisTransforms = new Transform3D[128];

	[Export] MeshInstance3D animatedObjectMesh;
	[Export] Node3D animatedBody;
	public ShaderMaterial material;
    public override void _Ready()
    {
        thisAnimationPlayer = GetChild<AnimationPlayer>(0);
		GameControl.instance.OnGameStateChanged += OnChangeState;

		if(animatedRefrence == -1)
			QueueFree();
		
		material = (ShaderMaterial)animatedObjectMesh.GetSurfaceOverrideMaterial(0).Duplicate(true);
		animatedObjectMesh.SetSurfaceOverrideMaterial(0, material);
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
			SceneData parent = GetParent<SceneData>();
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
			thisAnimationPlayer.Play();
		}
		else if(isPlaying)
		{
			isPlaying = false;
			
			//collect and pause animated here
		}

		
	}

	public Transform3D CollectTransform()
	{
		thisAnimationPlayer.Pause();
		Transform3D tempTrans = new Transform3D();
		tempTrans.Basis = animatedBody.GlobalTransform.Basis;
		tempTrans.Origin = animatedBody.GlobalTransform.Origin;
		return tempTrans;

	}
}
