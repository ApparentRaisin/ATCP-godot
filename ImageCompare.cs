using Godot;
using System;
using System.Threading.Tasks;

public partial class ImageCompare : SubViewport
{
	RenderingDevice localDevice;
	[Export] string location;

	Rid buffer;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		localDevice = RenderingServer.CreateLocalRenderingDevice();
		RDShaderFile computeShader = GD.Load<RDShaderFile>("res://Compositor/GLSLCompareImage.glsl");
		RDShaderSpirV shaderByteCode = computeShader.GetSpirV();
		var shader = localDevice.ShaderCreateFromSpirV(shaderByteCode);

		float[] input = {0};
		byte[] inputBytes = new byte[sizeof(float)];
		Buffer.BlockCopy(input, 0, inputBytes, 0, inputBytes.Length);

		buffer = localDevice.StorageBufferCreate((uint)inputBytes.Length, inputBytes);

		RDUniform unifrom = new RDUniform
		{
			UniformType = RenderingDevice.UniformType.StorageBuffer,
			Binding = 0
		};

		unifrom.AddId(buffer);

		var uniformSet = localDevice.UniformSetCreate([unifrom], shader, 0);

		//pipeline creation defined by shader
		Rid pipeline = localDevice.ComputePipelineCreate(shader);
		long computeList = localDevice.ComputeListBegin();
		localDevice.ComputeListBindComputePipeline(computeList, pipeline);
		localDevice.ComputeListBindUniformSet(computeList, uniformSet, 0);
		localDevice.ComputeListDispatch(computeList, xGroups: 1, yGroups: 1, zGroups: 1);
		localDevice.ComputeListEnd();

		SubmitAndSync(0.1f);

	}

	public async void SubmitAndSync(float waitTime)
	{
		localDevice.Submit();
		await ToSignal(GetTree().CreateTimer(waitTime), "timeout");
		localDevice.Sync();

		var outputBytes = localDevice.BufferGetData(buffer);
		var output = new float[1];
		Buffer.BlockCopy(outputBytes, 0, output, 0, outputBytes.Length);

		GD.Print("Output: ", string.Join(", ", output));
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
