using Godot;
using System;

public enum GameState {none, playing, mainMenu, paintingMenu, moving, painting, zoom};
public partial class GameControl : Node3D
{
	public bool isPaused = false;

	public static GameControl instance;

	[Signal] public delegate void PauseGameEventHandler(bool state);
	[Signal] public delegate void OnGameStateChangedEventHandler();

	public GameState currentGameState = GameState.mainMenu;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		instance = this;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("Escape") && Input.MouseMode != Input.MouseModeEnum.Visible)
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
		else if(Input.IsActionJustPressed("LeftClick") && Input.MouseMode != Input.MouseModeEnum.Captured && isPaused == false)
		{
			Input.MouseMode = Input.MouseModeEnum.Captured;
		}
	}

	public void SetPauseState(bool state)
	{
		isPaused = state;
		Input.MouseMode = state? Input.MouseModeEnum.Hidden : Input.MouseModeEnum.Captured;
		EmitSignal(SignalName.PauseGame, state);
	}

	public void SetGameState(GameState gameState)
	{
		currentGameState = gameState;
		EmitSignal(SignalName.OnGameStateChanged, null);
	}
}
