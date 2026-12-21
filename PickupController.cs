using Godot;
using System;

public partial class PickupController : Node3D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		PhysicsDirectSpaceState3D spacestate = GetWorld3D().DirectSpaceState;
		PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(GlobalPosition, GlobalPosition - GlobalTransform.Basis.Z * 3);

		var result = spacestate.IntersectRay(query);

		if(result.Count > 0)
		{
			GD.Print(result["collider"]);
		}

		
	}
}
