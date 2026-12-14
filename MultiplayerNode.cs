using Godot;
using System;
using Godot.Collections;

public partial class MultiplayerNode : Node3D
{
	[Export] Node3D characterNode;

	ShaderMaterial material;

	Transform3D[] thisTransforms = new Transform3D[128];

	[Export] MeshInstance3D bodyMesh;

	bool isPlaying = true;
	public void UpdatePosition(Vector3 newPosition, Vector3 newRotation)
	{
		characterNode.Rotation = newRotation;
		characterNode.Position = newPosition;
	}

    public override void _Ready()
    {
		GameControl.instance.OnGameStateChanged += OnChangeState;

        material = (ShaderMaterial)bodyMesh.GetSurfaceOverrideMaterial(0).Duplicate(true);
		bodyMesh.SetSurfaceOverrideMaterial(0, material);
		PaintingController.instance.paintingMaterials.Add(material);
		material?.SetShaderParameter("_CapturedTransforms", new Array<Transform3D>(thisTransforms));
    }

	void OnChangeState()
	{
		if(GameControl.instance.currentGameState == GameState.playing)
		{
			isPlaying = true;
		}
		else if(isPlaying)
		{
			isPlaying = false;
		}
	}

	public Transform3D CollectTransform()
	{
		Transform3D tempTrans = new Transform3D();
		tempTrans.Basis = bodyMesh.GlobalTransform.Basis;
		tempTrans.Origin = bodyMesh.GlobalTransform.Origin;
		return tempTrans;

	}

	public void SetTransforms()
	{
		GD.Print(Multiplayer.GetUniqueId());
		
		for(int i = 0; i < 128; i ++)
		{
			thisTransforms[i] = PaintingController.instance.playerTransforms[i * 8 + Multiplayer.GetUniqueId()];
		}

		material?.SetShaderParameter("_CapturedTransforms", new Array<Transform3D>(thisTransforms));
	}

}
