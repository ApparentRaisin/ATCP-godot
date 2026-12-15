using Godot;
using System;
using Godot.Collections;

public partial class MultiplayerNode : Node3D
{
	[Export] Node3D characterNode;

	ShaderMaterial material;

	Transform3D[] thisTransforms = new Transform3D[128];

	[Export] MeshInstance3D bodyMesh;

	[Export] public int thisPlayerID = -1, paintID = -1, last = -1;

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

    public override void _Process(double delta)
	{
		if(last != thisPlayerID)
		{
			GD.Print(Multiplayer.GetUniqueId() + " is adding " + thisPlayerID + " is paintID " + paintID);
			NetworkManager.instance.AddPlayerNode(this, thisPlayerID);
			last = thisPlayerID;
		}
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
		for(int i = 0; i < 128; i ++)
		{
			thisTransforms[i] = PaintingController.instance.playerTransforms[i * 8 + paintID];
		}

		//GD.Print("stored: " + thisTransforms[0].Basis);
		//GD.Print("current: " + bodyMesh.GlobalTransform.Basis);

		material?.SetShaderParameter("_CapturedTransforms", new Array<Transform3D>(thisTransforms));
	}

}
