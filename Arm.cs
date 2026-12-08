using Godot;
using System;

[Tool]
public partial class Arm : Skeleton3D
{
	[Export] Node3D EndPoint;
	[Export] ShaderMaterial material;
	[Export] Skeleton3D skeleton;

	[Export] GeometryInstance3D thisInstance;
	[Export] TwoBoneIK3D Ik;

	[Export] float factor, offset, setHand;
	bool added = false;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
		if(skeleton != null && added == false)
		{
			//GD.Print("Set");
			added = true;
			skeleton.SkeletonUpdated += SkeletonUpdate;
			
		}

		if(skeleton != null && skeleton.GetBoneCount() < 2)
		{
			GD.Print("make");
			skeleton.AddBone("One");
			skeleton.AddBone("Two");
			skeleton.AddBone("Three");
		}

		thisInstance.SetInstanceShaderParameter("_Factor", factor);
		thisInstance.SetInstanceShaderParameter("_Offset", offset);
		thisInstance.SetInstanceShaderParameter("_Endpoint", EndPoint.GlobalTransform.Basis.Z);
		thisInstance.SetInstanceShaderParameter("_SetHand", setHand);
	
	}

	void SkeletonUpdate()
	{
		thisInstance.SetInstanceShaderParameter("_Elbow", (skeleton.GetBoneGlobalPose(1).Origin));
		thisInstance.SetInstanceShaderParameter("_Hand", (skeleton.GetBoneGlobalPose(2).Origin));
	}
}
