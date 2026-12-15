using Godot;
using Godot.Collections;
public partial class AnimatedCharacterController : Node3D
{
	[Export] Array<Node3D> feet;
	[Export] float time;

	[Export] Node3D marker, marker2;
	[Export] Array<Node3D> footMarker;

	[Export(PropertyHint.Layers3DPhysics)] uint layers;

	[Export] float stepDistance, feetSpread, footHeight, forward;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	int current;
	bool stepping = false;
	Vector3 lastPos;

	Vector3 p;

	Vector3 lastDir;
	int last;
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
		Vector3 direciton = (GlobalPosition-lastPos).Normalized();
		if(direciton.Length() > 0)
		{
			//lastDir = direciton;
		}
		lastPos = GlobalPosition;
		
		//GD.Print(direciton);

		for(int i = 0; i < feet.Count; i++)
		{
			
			if(i != current && stepping)
			{
				//if(result.Count > 0)
					//feet[i].Position = (Vector3)result["position"] + Vector3.Up*footHeight;
			}
		}

		PhysicsDirectSpaceState3D spacestate = GetWorld3D().DirectSpaceState;
		PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(GlobalPosition, GlobalPosition + Vector3.Down);
			//query.CollideWithAreas = true;

			//stored as Godot Dictionary
		var result = spacestate.IntersectRay(query);

		if(result.Count <= 0)
		{
			for(int i = 0; i < feet.Count; i++)
			{
				feet[i].GlobalPosition += (footMarker[i].GlobalPosition - feet[i].GlobalPosition).Normalized() * (float)delta * forward;
			}
		}

		Vector3 feetMid = (feet[1].GlobalPosition + (feet[0].GlobalPosition - feet[1].GlobalPosition)/2);

		marker2.GlobalPosition = feetMid;
		marker.GlobalPosition = p;
		

		

		Vector3 pos = footMarker[current].GlobalPosition + lastDir * stepDistance * 1.5f;

		if(stepping == true)
		{
			Step(current, p, pos, (float)delta);
			return;
		}

		if((feetMid*new Vector3(1,0,1) - GlobalPosition*new Vector3(1,0,1)).Length() > stepDistance)
		{
			
			current = 0;
			if((GlobalPosition*new Vector3(1,0,1) - feet[1].GlobalPosition*new Vector3(1,0,1)).Length() >= (GlobalPosition*new Vector3(1,0,1) - feet[0].GlobalPosition*new Vector3(1,0,1)).Length())
			{
				current = 1;
			}

			p = feet[current].GlobalPosition;

			lastDir = direciton;

			stepping = true;
		}
			

		if((feet[1].GlobalPosition*new Vector3(1,0,1) - feet[0].GlobalPosition*new Vector3(1,0,1)).Length() < feetSpread)
		{
			//GD.Print("spread");
			current = 0;
			if((GlobalPosition*new Vector3(1,0,1) - feet[1].GlobalPosition*new Vector3(1,0,1)).Length() <= (GlobalPosition*new Vector3(1,0,1) - feet[0].GlobalPosition*new Vector3(1,0,1)).Length())
			{
				current = 1;
			}

			p = feet[current].GlobalPosition;

			//lastDir = Vector3.Zero;

			stepping = true;
		}
		

		
	}

	void Step(int foot, Vector3 start, Vector3 pos, float delta)
	{
		stepping = true;
		PhysicsDirectSpaceState3D spacestate = GetWorld3D().DirectSpaceState;
		PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(pos + Vector3.Up * 2, pos + Vector3.Down * 4, layers);
		//query.CollideWithAreas = true;
		//stored as Godot Dictionary
		var result = spacestate.IntersectRay(query);
		//GD.Print(result.Count);
		if(result.Count > 0)
			pos = (Vector3)result["position"] + Vector3.Up*footHeight;

		/*Tween sub = CreateTween();
		sub.TweenProperty(feet[foot], "global_position:y", feet[current].GlobalPosition.Y + 0.5f, time/2f);
		sub.TweenProperty(feet[foot], "global_position:y", pos.Y, time/2f);
		Tween footTween = CreateTween();
		footTween.Finished += StepComplete;
		
		footTween.TweenProperty(feet[foot], "global_position:x", pos.X, time);
		footTween.Parallel().TweenProperty(feet[foot], "global_position:z", pos.Z, time);
		footTween.Parallel().TweenSubtween(sub);*/

		float distance = (feet[foot].GlobalPosition*new Vector3(1,0,1) - pos*new Vector3(1,0,1)).Length()/(start - pos).Length();

		feet[foot].GlobalPosition += (pos - feet[foot].GlobalPosition).Normalized() * delta * forward;
		
		float v = Mathf.Clamp((feet[foot].GlobalPosition*new Vector3(1,0,1) - pos*new Vector3(1,0,1)).Length(),0f,1f);
		
		float y = Mathf.Pow(Mathf.Sin(distance * Mathf.Pi),2) * 0.5f + pos.Y;
		feet[foot].GlobalPosition =new Vector3(feet[foot].GlobalPosition.X, y, feet[foot].GlobalPosition.Z);
		if(distance < 0.1)
		{
			StepComplete();
		}
	}


	void StepComplete()
	{
		stepping = false;
	}
}
