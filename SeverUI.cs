using Godot;
using System;

public partial class SeverUI : Control
{
	[Export] LineEdit line;
	[Export] Button connect, create;

	[Export] TextureRect tex;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		connect.ButtonDown += Connect;
		create.ButtonDown += Create;
		NetworkManager.instance.OnRecieveImage += ReceieveImage;
		NetworkManager.instance.OnFinishRecieveImages += FinishingRecieveImages;
		GameControl.instance.SetGameState(GameState.mainMenu);
		GameControl.instance.SetPauseState(true);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	void ReceieveImage(byte[] bytes, int currentImage)
	{
		if (Multiplayer.IsServer())
		{
			Image img = new Image();//(960,540, false, Image.Format.Rgba8, bytes);
			img.LoadPngFromBuffer(bytes);
			PaintingController.instance.SaveImage(img, currentImage);
			PaintingController.instance.DecodePng(img, currentImage);
			NetworkManager.instance.SendDrawingImage(img, currentImage);
		}
		else
		{
			Image img = new Image();//(960,540, false, Image.Format.Rgba8, bytes);
			img.LoadPngFromBuffer(bytes);
			PaintingController.instance.SaveImage(img, currentImage);
			PaintingController.instance.DecodePng(img, currentImage);
		}
	}

	void FinishingRecieveImages()
	{
		GD.Print("Recieve");
		PaintingController.instance.SendCameraDataToShader("_TextureData", false);
		PaintingController.instance.UpdateMaterials();
	}

	void Connect()
	{
		NetworkManager.instance.ConnectToServer(line.Text);

		GameControl.instance.SetGameState(GameState.playing);
		GameControl.instance.SetPauseState(false);

		((Control)GetParent()).Visible = false;
	}

	void Create()
	{
		string name = NetworkManager.instance.StartServer();
		line.Text = name;
		line.Editable = false;
		DisplayServer.ClipboardSet(name);
	

		PaintingController.instance.LoadImages();

		GameControl.instance.SetGameState(GameState.playing);
		GameControl.instance.SetPauseState(false);

		((Control)GetParent()).Visible = false;
	}

}
