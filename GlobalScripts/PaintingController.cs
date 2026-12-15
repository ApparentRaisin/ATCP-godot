using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

[Tool]
public partial class PaintingController : Node
{
	public static PaintingController instance;
	CameraDataStruct[] activeCameraData = new CameraDataStruct[8];

	public List<ShaderMaterial> paintingMaterials = new List<ShaderMaterial>();

	int currentCamera = 0, currentDrawingRef = -1;

	DrawableTexture2D currentDrawingTexture, drawingBackBuffer;

	GradientTexture2D circle;
	public Texture2D brushTexture;

	[Export] Texture2DArray currentSceneTextures;

	ImageTexture clearTex;
	
	public Texture2D colorLookup;
	Image colorLookupImage;

	ShaderMaterial clearMaterial, paintMaterial, copyMaterial;

	public int zoomAmount = 1;
	public Vector2 zoomPosition = Vector2.Zero;
	public override void _Ready()
	{
		
		instance = this;
		
		currentDrawingTexture = new DrawableTexture2D();
		currentDrawingTexture.Setup(960,540, DrawableTexture2D.DrawableFormat.Rgba8, new Color(0,0,0,0));

		drawingBackBuffer = new DrawableTexture2D();
		drawingBackBuffer.Setup(960,540, DrawableTexture2D.DrawableFormat.Rgba8, new Color(0,0,0,0));

		currentSceneTextures = new Texture2DArray();
		Array<Image> temp = new Array<Image>();

		clearMaterial = new ShaderMaterial();
		clearMaterial.Shader = GD.Load<Shader>("res://BlitShaders/Clear.gdshader");

		paintMaterial = new ShaderMaterial() { Shader = GD.Load<Shader>("res://BlitShaders/PaintBlit.gdshader") };
		paintMaterial.SetShaderParameter("_DrawTextureBackBuffer", drawingBackBuffer);

		copyMaterial = new ShaderMaterial() { Shader = GD.Load<Shader>("res://BlitShaders/Copy.gdshader")};

		colorLookup = GD.Load<Texture2D>("res://GlobalTextures/1616hsl.png");
		colorLookupImage = colorLookup.GetImage();

		for(int i =0; i < 128; i++)
		{
			temp.Add(Image.CreateEmpty(960,540, false, Image.Format.Rgba8));
		}

		currentSceneTextures.CreateFromImages(temp);

		circle = new GradientTexture2D();
		circle.Fill = GradientTexture2D.FillEnum.Radial;
		circle.FillFrom = new Vector2(0.5f,0.5f);
		circle.FillTo = new Vector2(0.5f,1f);
		circle.Gradient = new Gradient();
		circle.Gradient.SetColor(0, Colors.White);
		circle.Gradient.SetColor(1,new Color(0,0,0,0));

		Image image = Image.CreateEmpty(960,540, false, Image.Format.Rgba8);
		image.Fill(new Color(0,0,0,0));
		clearTex = ImageTexture.CreateFromImage(image);

		Rect2I rect = new Rect2I(new Vector2I(0,0), new Vector2I(960,540));
		currentDrawingTexture.BlitRect(rect, clearTex, null, 0, clearMaterial);

		currentDirectory = DirAccess.Open("user://");
		if(OS.GetCmdlineUserArgs().Length > 0)
		{
			if(!currentDirectory.DirExists(OS.GetCmdlineUserArgs()[0]))
			currentDirectory.MakeDir(OS.GetCmdlineUserArgs()[0]);
		
			currentDirectory.ChangeDir(currentDirectory.GetCurrentDir() + "/" + OS.GetCmdlineUserArgs()[0]);
		}

		if(!currentDirectory.DirExists("Scenes"))
			currentDirectory.MakeDir("Scenes");
		
		currentDirectory.ChangeDir(currentDirectory.GetCurrentDir() + "/Scenes");

		if(!currentDirectory.DirExists(GetTree().CurrentScene.Name))
			currentDirectory.MakeDir(GetTree().CurrentScene.Name);
		
		currentDirectory.ChangeDir(currentDirectory.GetCurrentDir() + "/" + GetTree().CurrentScene.Name);
	}

	public Color GetColorFromLookup(int x, int y)
	{
		return colorLookupImage.GetPixel(x*32+16,y*32+16);
	}

    public override void _Process(double delta)
    {
		if (Engine.IsEditorHint() && instance == null)
		{
			instance = this;
			colorLookup = GD.Load<Texture2D>("res://GlobalTextures/1616hsl.png");
			colorLookupImage = colorLookup.GetImage();
		}        
    }

	[Signal] public delegate void OnZoomChangeEventHandler(bool doTween);

	public void ChangeZoom(int zoom, Vector2 center)
	{
		float oldZoom = zoomAmount;
		zoomAmount = zoom;
		zoomAmount = zoomAmount < 1 ? 1 : zoomAmount;
		zoomAmount = zoomAmount > 16 ? 16 : zoomAmount;
		Vector2 offset = center * (1f/oldZoom) * 0.5f;
		zoomPosition += offset;


		ContainView();
		EmitSignal("OnZoomChange", [true]);
	}

	public void ChangeZoom(int zoom)
	{
		
		zoomAmount = zoom;
		zoomAmount = zoomAmount < 1 ? 1 : zoomAmount;
		zoomPosition -= ((1f/zoomAmount)) * Vector2.One * 0.25f;
		ContainView();
		EmitSignal("OnZoomChange", [true]);
	}

	public void MoveWindow(Vector2 position)
	{
		zoomPosition += position;
		ContainView();
		EmitSignal("OnZoomChange", [false]);
	}

	void ContainView()
	{
		Vector2 diff = zoomPosition;
		if(diff.X < 0)
		{
			zoomPosition.X = 0;
		}

		if(diff.Y < 0)
		{
			zoomPosition.Y = 0;
		}

		diff = zoomPosition + new Vector2((1f/(float)zoomAmount),(1f/(float)zoomAmount));
		if(diff.X > 1)
		{
			zoomPosition.X = 1 - (1f/(float)zoomAmount);
		}

		if(diff.Y > 1)
		{
			zoomPosition.Y =  1 - (1f/(float)zoomAmount);
		}
	}
	public float color;
	public int size = 120;

	public void SetSize(int delta)
	{
		size += delta;
	}
	public void Paint(Vector2 mousePos)
	{
		mousePos /= GetViewport().GetVisibleRect().Size;
		Vector2I intPos = new Vector2I(Mathf.RoundToInt((mousePos.X+zoomPosition.X*zoomAmount) * 960), Mathf.RoundToInt((mousePos.Y+zoomPosition.Y*zoomAmount) * 540)) / zoomAmount;
		Vector2I vSize = new Vector2I(size, size) / zoomAmount;
		Rect2I rect = new Rect2I(intPos - vSize/2, vSize);
		paintMaterial.SetShaderParameter("_ColorValue", color/256f);
		currentDrawingTexture.BlitRect(rect, brushTexture, null, 0, paintMaterial);
		foreach(ShaderMaterial mat in paintingMaterials)
		{
			mat.SetShaderParameter("_CurrentDrawingTexture", currentDrawingTexture);
		}
		Rect2I screenRect = new Rect2I(new Vector2I(0,0), new Vector2I(960,540));
		drawingBackBuffer.BlitRect(screenRect, currentDrawingTexture, null, 0, copyMaterial);
		//paintMaterial.SetShaderParameter("_DrawTextureBackBuffer", drawingBackBuffer);
		Image img = currentDrawingTexture.GetImage();
		EncodePng(img, activeProjections[0],activeTransform[0], currentDrawingRef);
		NetworkManager.instance.SendDrawingImage(img, currentDrawingRef);
	}

	public override void _Notification(int what)
	{
    	if (what == NotificationWMCloseRequest)
    	{
			SaveCameraData(0);
        	GetTree().Quit(); // default behavior
    	}
	}

	public void SetDepthTexture(Texture2D depthTexture)
	{
		paintMaterial.SetShaderParameter("_DepthTexture", depthTexture);
		paintMaterial.SetShaderParameter("_ViewportSize", depthTexture.GetSize());
	}

	public void SetCamera(int player, Transform3D transform, Projection projection)
	{
		
		activeCameraData[player] = new CameraDataStruct(transform, projection);

		currentDrawingRef = currentCamera;

		foreach(ShaderMaterial mat in paintingMaterials)
		{
			mat.SetShaderParameter("_CurrentDrawingTexture", currentDrawingTexture);
		}

		for(int i = 0; i < activeAnimatedTransform.Count; i++)
		{
			animatedTransforms[(currentCamera*80) + i] = activeAnimatedTransform[i].CollectTransform();
		}

		foreach(int key in NetworkManager.instance.players.Keys)
		{
			playerTransforms[(currentCamera*8) + NetworkManager.instance.players[key].paintID] = NetworkManager.instance.players[key].CollectTransform();
		}

		currentCamera++;

		UpdateMaterials();

		if(player >= activeProjections.Count)
		{
			activeProjections.Add(projection);
			activeTransform.Add(transform);
		}
		else
		{
			activeProjections[player] = projection;
			activeTransform[player] = transform;
		}

		SendCameraDataToShader("_CameraData", true);

		Image img = currentDrawingTexture.GetImage();
		EncodePng(img, activeProjections[0],activeTransform[0], currentDrawingRef);

		NetworkManager.instance.SendDrawingImage(img, currentDrawingRef);
	}
	Projection[] projections = new Projection[128];
	Transform3D[] transforms = new Transform3D[128];
	public Transform3D[] animatedTransforms = new Transform3D[80 * 128];
	public Transform3D[] playerTransforms = new Transform3D[8 * 128];
	Array<Projection> activeProjections = new Array<Projection>();
	Array<Transform3D> activeTransform = new Array<Transform3D>();
	Array<AnimatedNode> activeAnimatedTransform = new Array<AnimatedNode>();

	public void SetAnimatedTransArray(Array<AnimatedNode> currentAnimated)
	{
		activeAnimatedTransform = currentAnimated;
	}
	public void SendCameraDataToShader(string shaderVariable, bool useActiveTextures)
	{
		foreach(ShaderMaterial mat in paintingMaterials)
		{
			mat.SetShaderParameter(shaderVariable + "_Transform", useActiveTextures? activeTransform : new Array<Transform3D>(transforms));
			mat.SetShaderParameter(shaderVariable + "_Projection", useActiveTextures? activeProjections : new Array<Projection>(projections));
			
		}
	}
	public void SaveCameraData(int player)
	{
		Transform3D tempTrans = new Transform3D();
		tempTrans.Basis = activeTransform[player].Basis;
		tempTrans.Origin = activeTransform[player].Origin;
		transforms[currentDrawingRef] = (tempTrans);
		Projection tempProjection = new Projection();
		tempProjection.X = activeProjections[player].X;
		tempProjection.Y = activeProjections[player].Y;
		tempProjection.Z = activeProjections[player].Z;
		tempProjection.W = activeProjections[player].W;
		projections[currentDrawingRef] = (tempProjection);

		SendCameraDataToShader("_TextureData", false);
		Image currentDrawingImage = currentDrawingTexture.GetImage();

		EncodePng(currentDrawingImage, tempProjection, tempTrans, currentDrawingRef);

		SaveImage(currentDrawingImage);//.SavePng(currentDirectory.GetCurrentDir() + "/"+ (GetTree().CurrentScene.Name) + "_" + currentCamera + ".png");
		NetworkManager.instance.SendDrawingImage(currentDrawingImage, currentDrawingRef);
		//Save Texture
		currentSceneTextures.UpdateLayer(currentDrawingImage, currentDrawingRef);
		
		//currentCamera++;
		currentDrawingRef = -1;

		UpdateMaterials();

		Rect2I rect = new Rect2I(new Vector2I(0,0), new Vector2I(960,540));
		currentDrawingTexture.BlitRect(rect, clearTex, null, 0, clearMaterial);
		drawingBackBuffer.BlitRect(rect, clearTex, null, 0, clearMaterial);
		foreach(ShaderMaterial mat in paintingMaterials)
		{
			mat.SetShaderParameter("_CurrentDrawingTexture", currentDrawingTexture);
		}
	}
	public void SaveImage(Image toSave)
	{
		toSave.SavePng(currentDirectory.GetCurrentDir() + "/"+ (GetTree().CurrentScene.Name) + "_" + currentDrawingRef + ".png");
		pngImages.Add(toSave.SavePngToBuffer());
	}
	public void SaveImage(Image toSave, int imageRef)
	{
		toSave.SavePng(currentDirectory.GetCurrentDir() + "/"+ (GetTree().CurrentScene.Name) + "_" + imageRef + ".png");
		pngImages.Add(toSave.SavePngToBuffer());
	}
	DirAccess currentDirectory;
	public List<byte[]> pngImages = new List<byte[]>();
	public void LoadImages()
	{	
		foreach(string loc in currentDirectory.GetFiles())
		{
			if(loc.Split('.')[1] == "png")
			{
				Image img = Image.LoadFromFile(currentDirectory.GetCurrentDir() + "/" + loc);
				pngImages.Add(img.SavePngToBuffer());
				DecodePng(img);
			}
		}

		SendCameraDataToShader("_TextureData", false);
		UpdateMaterials();
	}
	public void UpdateMaterials()
	{
		foreach(ShaderMaterial mat in paintingMaterials)
		{
			mat.SetShaderParameter("_CameraTextureArray", currentSceneTextures);
			mat.SetShaderParameter("_TexCount", currentCamera);
			mat.SetShaderParameter("_CurrentTextureRefrence", currentDrawingRef);
		}

		//Update all animated objects here
		for(int i = 0; i < activeAnimatedTransform.Count; i++)
		{
			activeAnimatedTransform[i].SetTransforms();
		}

		foreach(int key in NetworkManager.instance.players.Keys)
		{
			NetworkManager.instance.players[key].SetTransforms();
		}
			
		
	}
	Color EncodeFloatRGBA(float v)
	{
    	uint vi = (uint)(v * (256.0f * 256.0f * 256.0f * 256.0f));
    	int ex = (int)(vi / (256 * 256 * 256) % 256);
    	int ey = (int)((vi / (256 * 256)) % 256);
    	int ez = (int)((vi / (256)) % 256);
    	int ew = (int)(vi % 256);
    	Color e = new Color(ex / 255.0f, ey / 255.0f, ez / 255.0f, ew / 255.0f);
		
    	return e;
	}
	float DecodeFloatRGBA(Color enc) 
	{
		//enc = enc.SrgbToLinear();
    	uint ex = (uint)(enc.R * 255);
    	uint ey = (uint)(enc.G * 255);
    	uint ez = (uint)(enc.B * 255);
    	uint ew = (uint)(enc.A * 255);
    	float v = (ex << 24) + (ey << 16) + (ez << 8) + ew;
    	return v / (256.0f * 256.0f * 256.0f * 256.0f);
	}
	void EncodePng(Image tex, Projection camera, Transform3D transform, int imageRef)
	{
		tex.SetPixel(0,0,EncodeFloatRGBA((camera.X.X+100f) /200f));
		tex.SetPixel(0,1,EncodeFloatRGBA((camera.X.Y+100f) /200f));
		tex.SetPixel(0,2,EncodeFloatRGBA((camera.X.Z+100f) /200f));
		tex.SetPixel(0,3,EncodeFloatRGBA((camera.X.W+100f) /200f));
		tex.SetPixel(0,4,EncodeFloatRGBA((camera.Y.X+100f) /200f));
		tex.SetPixel(0,5,EncodeFloatRGBA((camera.Y.Y+100f) /200f));
		tex.SetPixel(0,6,EncodeFloatRGBA((camera.Y.Z+100f) /200f));
		tex.SetPixel(0,7,EncodeFloatRGBA((camera.Y.W+100f) /200f));
		tex.SetPixel(0,8,EncodeFloatRGBA((camera.Z.X+100f) /200f));
		tex.SetPixel(0,9,EncodeFloatRGBA((camera.Z.Y+100f) /200f));
		tex.SetPixel(0,10,EncodeFloatRGBA((camera.Z.Z+100f)/200f));
		tex.SetPixel(0,11,EncodeFloatRGBA((camera.Z.W+100f)/200f));
		tex.SetPixel(0,12,EncodeFloatRGBA((camera.W.X+100f)/200f));
		tex.SetPixel(0,13,EncodeFloatRGBA((camera.W.Y+100f)/200f));
		tex.SetPixel(0,14,EncodeFloatRGBA((camera.W.Z+100f)/200f));
		tex.SetPixel(0,15,EncodeFloatRGBA((camera.W.W+100f)/200f));

		tex.SetPixel(1,0 ,EncodeFloatRGBA((transform.Basis.Row0.X+100f)/200f));
		tex.SetPixel(1,1 ,EncodeFloatRGBA((transform.Basis.Row0.Y+100f)/200f));
		tex.SetPixel(1,2 ,EncodeFloatRGBA((transform.Basis.Row0.Z+100f)/200f));
		tex.SetPixel(1,3 ,EncodeFloatRGBA((transform.Basis.Row1.X+100f)/200f));
		tex.SetPixel(1,4 ,EncodeFloatRGBA((transform.Basis.Row1.Y+100f)/200f));
		tex.SetPixel(1,5 ,EncodeFloatRGBA((transform.Basis.Row1.Z+100f)/200f));
		tex.SetPixel(1,6 ,EncodeFloatRGBA((transform.Basis.Row2.X+100f)/200f));
		tex.SetPixel(1,7 ,EncodeFloatRGBA((transform.Basis.Row2.Y+100f)/200f));
		tex.SetPixel(1,8 ,EncodeFloatRGBA((transform.Basis.Row2.Z+100f)/200f));
		tex.SetPixel(1,9 ,EncodeFloatRGBA((transform.Origin.X+100f)/200f));
		tex.SetPixel(1,10,EncodeFloatRGBA((transform.Origin.Y+100f)/200f));
		tex.SetPixel(1,11,EncodeFloatRGBA((transform.Origin.Z+100f)/200f));

		
		for(int i = 0; i < 80; i++)
		{
			EncodeTransform((imageRef) * 80 + i, (imageRef) * 80 + i - (currentDrawingRef * 80), animatedTransforms, tex, 0);
		}

		//GD.Print("Encode " + Multiplayer.GetUniqueId() + ": " +  DecodeTransform(tex,0,0));

		for(int i = 0; i < 8; i++)
		{
			
			EncodeTransform((imageRef) * 8 + i, i, playerTransforms, tex, 1);
		}
	}
	void EncodeTransform(int transRef, int c, Transform3D[] fromArray, Image tex, int yOffset)
	{
		tex.SetPixel(c*12,		tex.GetHeight()-(1+yOffset),EncodeFloatRGBA((fromArray[transRef].Basis.Row0.X+100f)/200f));
		tex.SetPixel(c*12+1,	tex.GetHeight()-(1+yOffset),EncodeFloatRGBA((fromArray[transRef].Basis.Row0.Y+100f)/200f));
		tex.SetPixel(c*12+2,	tex.GetHeight()-(1+yOffset),EncodeFloatRGBA((fromArray[transRef].Basis.Row0.Z+100f)/200f));
		tex.SetPixel(c*12+3,	tex.GetHeight()-(1+yOffset),EncodeFloatRGBA((fromArray[transRef].Basis.Row1.X+100f)/200f));
		tex.SetPixel(c*12+4,	tex.GetHeight()-(1+yOffset),EncodeFloatRGBA((fromArray[transRef].Basis.Row1.Y+100f)/200f));
		tex.SetPixel(c*12+5,	tex.GetHeight()-(1+yOffset),EncodeFloatRGBA((fromArray[transRef].Basis.Row1.Z+100f)/200f));
		tex.SetPixel(c*12+6,	tex.GetHeight()-(1+yOffset),EncodeFloatRGBA((fromArray[transRef].Basis.Row2.X+100f)/200f));
		tex.SetPixel(c*12+7,	tex.GetHeight()-(1+yOffset),EncodeFloatRGBA((fromArray[transRef].Basis.Row2.Y+100f)/200f));
		tex.SetPixel(c*12+8,	tex.GetHeight()-(1+yOffset),EncodeFloatRGBA((fromArray[transRef].Basis.Row2.Z+100f)/200f));
		tex.SetPixel(c*12+9,	tex.GetHeight()-(1+yOffset),EncodeFloatRGBA((fromArray[transRef].Origin.X+100f)/200f));
		tex.SetPixel(c*12+10,	tex.GetHeight()-(1+yOffset),EncodeFloatRGBA((fromArray[transRef].Origin.Y+100f)/200f));
		tex.SetPixel(c*12+11,	tex.GetHeight()-(1+yOffset),EncodeFloatRGBA((fromArray[transRef].Origin.Z+100f)/200f));
	}
	Transform3D DecodeTransform(Image tex, int transRef, int yOffset)
	{
		Transform3D tempTrans = new Transform3D();
		int c = transRef;
		tempTrans.Basis.Row0.X = (DecodeFloatRGBA(	tex.GetPixel(c*12,		tex.GetHeight()-(1+yOffset))) * 200f) - 100f;
		tempTrans.Basis.Row0.Y = (DecodeFloatRGBA(	tex.GetPixel(c*12+1,	tex.GetHeight()-(1+yOffset))) * 200f) - 100f;
		tempTrans.Basis.Row0.Z = (DecodeFloatRGBA(	tex.GetPixel(c*12+2,	tex.GetHeight()-(1+yOffset))) * 200f) - 100f;
		tempTrans.Basis.Row1.X = (DecodeFloatRGBA(	tex.GetPixel(c*12+3,	tex.GetHeight()-(1+yOffset))) * 200f) - 100f;
		tempTrans.Basis.Row1.Y = (DecodeFloatRGBA(	tex.GetPixel(c*12+4,	tex.GetHeight()-(1+yOffset))) * 200f) - 100f;
		tempTrans.Basis.Row1.Z = (DecodeFloatRGBA(	tex.GetPixel(c*12+5,	tex.GetHeight()-(1+yOffset))) * 200f) - 100f;
		tempTrans.Basis.Row2.X = (DecodeFloatRGBA(	tex.GetPixel(c*12+6,	tex.GetHeight()-(1+yOffset))) * 200f) - 100f;
		tempTrans.Basis.Row2.Y = (DecodeFloatRGBA(	tex.GetPixel(c*12+7,	tex.GetHeight()-(1+yOffset))) * 200f) - 100f;
		tempTrans.Basis.Row2.Z = (DecodeFloatRGBA(	tex.GetPixel(c*12+8,	tex.GetHeight()-(1+yOffset))) * 200f) - 100f;
		tempTrans.Origin.X = (DecodeFloatRGBA(		tex.GetPixel(c*12+9,	tex.GetHeight()-(1+yOffset)))	* 200f) - 100f;
		tempTrans.Origin.Y = (DecodeFloatRGBA(		tex.GetPixel(c*12+10,	tex.GetHeight()-(1+yOffset)))	* 200f) - 100f;
		tempTrans.Origin.Z = (DecodeFloatRGBA(		tex.GetPixel(c*12+11,	tex.GetHeight()-(1+yOffset)))	* 200f) - 100f;
		return tempTrans;
	}
	public void DecodePng(Image tex)
	{
		Transform3D tempTrans = new Transform3D();
		Projection tempProjection = new Projection();

		tempProjection.X.X = (DecodeFloatRGBA(tex.GetPixel(0,0)) *200f)-100f;
		tempProjection.X.Y = (DecodeFloatRGBA(tex.GetPixel(0,1)) *200f)-100f;
		tempProjection.X.Z = (DecodeFloatRGBA(tex.GetPixel(0,2)) *200f)-100f;
		tempProjection.X.W = (DecodeFloatRGBA(tex.GetPixel(0,3)) *200f)-100f;
		tempProjection.Y.X = (DecodeFloatRGBA(tex.GetPixel(0,4)) *200f)-100f;
		tempProjection.Y.Y = (DecodeFloatRGBA(tex.GetPixel(0,5)) *200f)-100f;
		tempProjection.Y.Z = (DecodeFloatRGBA(tex.GetPixel(0,6)) *200f)-100f;
		tempProjection.Y.W = (DecodeFloatRGBA(tex.GetPixel(0,7)) *200f)-100f;
		tempProjection.Z.X = (DecodeFloatRGBA(tex.GetPixel(0,8)) *200f)-100f;
		tempProjection.Z.Y = (DecodeFloatRGBA(tex.GetPixel(0,9)) *200f)-100f;
		tempProjection.Z.Z = (DecodeFloatRGBA(tex.GetPixel(0,10))*200f)-100f;
		tempProjection.Z.W = (DecodeFloatRGBA(tex.GetPixel(0,11))*200f)-100f;
		tempProjection.W.X = (DecodeFloatRGBA(tex.GetPixel(0,12))*200f)-100f;
		tempProjection.W.Y = (DecodeFloatRGBA(tex.GetPixel(0,13))*200f)-100f;
		tempProjection.W.Z = (DecodeFloatRGBA(tex.GetPixel(0,14))*200f)-100f;
		tempProjection.W.W = (DecodeFloatRGBA(tex.GetPixel(0,15))*200f)-100f;

		tempTrans.Basis.Row0.X = (DecodeFloatRGBA(tex.GetPixel(1,0)) * 200f) - 100f;
		tempTrans.Basis.Row0.Y = (DecodeFloatRGBA(tex.GetPixel(1,1)) * 200f) - 100f;
		tempTrans.Basis.Row0.Z = (DecodeFloatRGBA(tex.GetPixel(1,2)) * 200f) - 100f;
		tempTrans.Basis.Row1.X = (DecodeFloatRGBA(tex.GetPixel(1,3)) * 200f) - 100f;
		tempTrans.Basis.Row1.Y = (DecodeFloatRGBA(tex.GetPixel(1,4)) * 200f) - 100f;
		tempTrans.Basis.Row1.Z = (DecodeFloatRGBA(tex.GetPixel(1,5)) * 200f) - 100f;
		tempTrans.Basis.Row2.X = (DecodeFloatRGBA(tex.GetPixel(1,6)) * 200f) - 100f;
		tempTrans.Basis.Row2.Y = (DecodeFloatRGBA(tex.GetPixel(1,7)) * 200f) - 100f;
		tempTrans.Basis.Row2.Z = (DecodeFloatRGBA(tex.GetPixel(1,8)) * 200f) - 100f;
		tempTrans.Origin.X = (DecodeFloatRGBA(tex.GetPixel(1,9))	 * 200f) - 100f;
		tempTrans.Origin.Y = (DecodeFloatRGBA(tex.GetPixel(1,10))	 * 200f) - 100f;
		tempTrans.Origin.Z = (DecodeFloatRGBA(tex.GetPixel(1,11))	 * 200f) - 100f;

		projections[currentCamera] = (tempProjection);
		
		transforms[currentCamera] = (tempTrans);

		
		for(int i = 0; i < 80; i++)
		{
			animatedTransforms[(currentCamera * 80) + i] = DecodeTransform(tex,i,0);
			//GD.Print("Decode " + Multiplayer.GetUniqueId() + ": " + animatedTransforms[(currentCamera * 80) + i]);
		}

		for(int i = 0; i < 8; i++)
		{
			playerTransforms[(currentCamera * 8) + i] = DecodeTransform(tex,i,1);
			
		}

		currentSceneTextures.UpdateLayer(tex, currentCamera);
		currentCamera++;
	}
	public void DecodePng(Image tex, int textRef)
	{
		Transform3D tempTrans = new Transform3D();
		Projection tempProjection = new Projection();

		tempProjection.X.X = (DecodeFloatRGBA(tex.GetPixel(0,0)) *200f)-100f;
		tempProjection.X.Y = (DecodeFloatRGBA(tex.GetPixel(0,1)) *200f)-100f;
		tempProjection.X.Z = (DecodeFloatRGBA(tex.GetPixel(0,2)) *200f)-100f;
		tempProjection.X.W = (DecodeFloatRGBA(tex.GetPixel(0,3)) *200f)-100f;
		tempProjection.Y.X = (DecodeFloatRGBA(tex.GetPixel(0,4)) *200f)-100f;
		tempProjection.Y.Y = (DecodeFloatRGBA(tex.GetPixel(0,5)) *200f)-100f;
		tempProjection.Y.Z = (DecodeFloatRGBA(tex.GetPixel(0,6)) *200f)-100f;
		tempProjection.Y.W = (DecodeFloatRGBA(tex.GetPixel(0,7)) *200f)-100f;
		tempProjection.Z.X = (DecodeFloatRGBA(tex.GetPixel(0,8)) *200f)-100f;
		tempProjection.Z.Y = (DecodeFloatRGBA(tex.GetPixel(0,9)) *200f)-100f;
		tempProjection.Z.Z = (DecodeFloatRGBA(tex.GetPixel(0,10))*200f)-100f;
		tempProjection.Z.W = (DecodeFloatRGBA(tex.GetPixel(0,11))*200f)-100f;
		tempProjection.W.X = (DecodeFloatRGBA(tex.GetPixel(0,12))*200f)-100f;
		tempProjection.W.Y = (DecodeFloatRGBA(tex.GetPixel(0,13))*200f)-100f;
		tempProjection.W.Z = (DecodeFloatRGBA(tex.GetPixel(0,14))*200f)-100f;
		tempProjection.W.W = (DecodeFloatRGBA(tex.GetPixel(0,15))*200f)-100f;

		tempTrans.Basis.Row0.X = (DecodeFloatRGBA(tex.GetPixel(1,0)) * 200f) - 100f;
		tempTrans.Basis.Row0.Y = (DecodeFloatRGBA(tex.GetPixel(1,1)) * 200f) - 100f;
		tempTrans.Basis.Row0.Z = (DecodeFloatRGBA(tex.GetPixel(1,2)) * 200f) - 100f;
		tempTrans.Basis.Row1.X = (DecodeFloatRGBA(tex.GetPixel(1,3)) * 200f) - 100f;
		tempTrans.Basis.Row1.Y = (DecodeFloatRGBA(tex.GetPixel(1,4)) * 200f) - 100f;
		tempTrans.Basis.Row1.Z = (DecodeFloatRGBA(tex.GetPixel(1,5)) * 200f) - 100f;
		tempTrans.Basis.Row2.X = (DecodeFloatRGBA(tex.GetPixel(1,6)) * 200f) - 100f;
		tempTrans.Basis.Row2.Y = (DecodeFloatRGBA(tex.GetPixel(1,7)) * 200f) - 100f;
		tempTrans.Basis.Row2.Z = (DecodeFloatRGBA(tex.GetPixel(1,8)) * 200f) - 100f;
		tempTrans.Origin.X = (DecodeFloatRGBA(tex.GetPixel(1,9))	 * 200f) - 100f;
		tempTrans.Origin.Y = (DecodeFloatRGBA(tex.GetPixel(1,10))	 * 200f) - 100f;
		tempTrans.Origin.Z = (DecodeFloatRGBA(tex.GetPixel(1,11))	 * 200f) - 100f;

		
		projections[textRef] = (tempProjection);
		
		transforms[textRef] = (tempTrans);
		currentSceneTextures.UpdateLayer(tex, textRef);
		
		if(currentCamera <= textRef)
		{
			currentCamera = textRef+1;
		}

		//GD.Print("Decode " + Multiplayer.GetUniqueId() + ": " + animatedTransforms[0]);
		for(int i = 0; i < 80; i++)
		{
			animatedTransforms[(textRef * 80) + i] = DecodeTransform(tex,i,0);
			//
		}

		for(int i = 0; i < 8; i++)
		{
			playerTransforms[(textRef * 8) + i] = DecodeTransform(tex,i,1);
			
		}

		GD.Print("Decode " + Multiplayer.GetUniqueId() + ": " + playerTransforms[0]);
		
		SendCameraDataToShader("_TextureData", false);
		UpdateMaterials();
	}
}

public struct CameraDataStruct
{
	public Transform3D transform;
	public Projection projection;

	public CameraDataStruct(Transform3D transform, Projection projection)
	{
		this.transform = transform.AffineInverse();
		this.projection = projection;
	}

	public CameraDataStruct(CameraDataStruct data)
	{
		transform = data.transform;
		projection = data.projection;
	}
}
