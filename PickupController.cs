using Godot;
using System;

public partial class PickupController : Node3D
{
	Node3D holdPoint;

	RigidBody3D currentOverObject, currentHoldingObect;
	uint currentHoldingMask;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		holdPoint = GetChild<Node3D>(0);
	}

	bool placing = false;

    public override void _PhysicsProcess(double delta)
	{
		
		uint mask = 1 << 3;
		Vector3 down = Vector3.Zero;
		float dist = 3;

		if(currentHoldingObect != null)
		{
			mask = 1 << 1;
			down = new Vector3(0,2,0);
			dist = 1;
		}

		PhysicsDirectSpaceState3D spacestate = GetWorld3D().DirectSpaceState;

		
		PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(GlobalPosition, GlobalPosition - GlobalTransform.Basis.Z * dist - down * 0.8f);
		
		query.CollisionMask = mask;
		
		var result = spacestate.IntersectRay(query);

		currentHoldingObect?.LinearVelocity = Vector3.Zero;
		currentHoldingObect?.AngularVelocity = Vector3.Zero;
		
		if(result.Count > 0)
		{
			if(currentHoldingObect == null)
			{
				currentOverObject = (RigidBody3D)result["collider"];
			}				
			else
			{
				placing = true;
				currentHoldingObect?.GlobalPosition = (Vector3)result["position"];
				currentHoldingObect?.GlobalRotation = holdPoint.GlobalRotation * Vector3.Up;
			}

			GD.Print(currentOverObject);
		}
		else
		{
			currentHoldingObect?.GlobalPosition = holdPoint.GlobalPosition;
			currentHoldingObect?.GlobalRotation = holdPoint.GlobalRotation;
			placing = false;
			currentOverObject = null;
		}
	}

	bool isPressed = false;
    public override void _UnhandledInput(InputEvent @event)
    {
		if (Input.IsActionJustPressed("LeftClick"))
		{
						
			if (currentHoldingObect == null && currentOverObject != null)
			{
				currentHoldingObect = currentOverObject;
				currentHoldingMask = currentHoldingObect.CollisionLayer;
				currentHoldingObect.CollisionLayer = 0;
			}

			return;

		}

		if (Input.IsActionJustReleased("LeftClick"))
		{
			if(currentHoldingObect != null)
			{
				isPressed = false;
				currentHoldingObect.CollisionLayer = currentHoldingMask;
				currentHoldingObect.Freeze = placing;
				if(placing)
					currentHoldingObect.GlobalPosition -= Vector3.Up * 0.1f;
				
				currentHoldingObect = null;
				currentOverObject = null;
				
				
			}
		}		
    }
}
