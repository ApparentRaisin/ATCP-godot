using Godot;

public partial class FirstPersonDrifter : CharacterBody3D
{
	Node3D cameraTransfrom;

	[Export] float minY, maxY, sensitivityX, sensitivityY, speed, jumpPower;
	[Export] Vector3 gravity;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
		cameraTransfrom = GetChildOrNull<Node3D>(0);
		GD.Print(cameraTransfrom);
	}

	Vector2[] mouseDelta = new Vector2[8];
	int currentDeltaRef = 0;

	float yVelocity = 0;
	public override void _Input(InputEvent @event)
	{
		if(GameControl.instance.isPaused)
			return;

		if(@event is InputEventMouseMotion motion)
		{
			mouseDelta[currentDeltaRef] = motion.ScreenRelative;
		}
	}
	
	public override void _PhysicsProcess(double delta)
	{
		if(!NetworkManager.isConnected)
			return;
		
		if(GameControl.instance.isPaused)
			return;

		//Averaging mouse delta over 8 inputs for smoothness
		Vector2 avrgDelta = Vector2.Zero;
		for(int i = 0; i < 8; i++)
		{
			avrgDelta += mouseDelta[i];
		}

		avrgDelta /= 8f;

		//resetting delta as input method doesnt ru nevery frame
		currentDeltaRef++;
		currentDeltaRef = currentDeltaRef % 8;
		mouseDelta[currentDeltaRef] = Vector2.Zero;

		RotateObjectLocal(Vector3.Up, -avrgDelta.X * (float)delta * sensitivityX);
		cameraTransfrom.RotateObjectLocal(Vector3.Right, -avrgDelta.Y * (float)delta * sensitivityY);
		cameraTransfrom.RotationDegrees = new Vector3(Mathf.Clamp(cameraTransfrom.RotationDegrees.X,minY,maxY),cameraTransfrom.RotationDegrees.Y, cameraTransfrom.RotationDegrees.Z);

		Vector2 inputVector = Input.GetVector("Horizontal -", "Horizontal +", "Vertical -", "Vertical +");
		Vector3 move = Transform.Basis.X * inputVector.X;
		move += Transform.Basis.Z * inputVector.Y;
		move *= speed;

		Vector3 tempVelocity = Velocity;
		tempVelocity.X = move.X;
		tempVelocity.Z = move.Z;

		if (Input.IsActionPressed("Jump") && IsOnFloor())
		{
			tempVelocity.Y = jumpPower;
		}

		Velocity = tempVelocity;
		Velocity += gravity;

		if (MoveAndSlide() || Velocity.Length() > 0.01f)
		{
			NetworkManager.instance.UpdatePosition(Position, Rotation);
		}
	}
}
