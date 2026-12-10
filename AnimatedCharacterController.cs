using Godot;
using System;

[Tool]
public partial class AnimatedCharacterController : Node3D
{
	[Export] Node3D leftFoot;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		PhysicsDirectSpaceState3D spacestate = GetWorld3D().DirectSpaceState;
		PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(leftFoot.Position, leftFoot.Position + Vector3.Down);
		//query.CollideWithAreas = true;

		//stored as Godot Dictionary
		var result = spacestate.IntersectRay(query);
		GD.Print(result);
		if(result.Keys.Count > 0)
		{
			leftFoot.Position = (Vector3)result["position"] + Vector3.Up*0.2f;
		}
		//
	}
}
